using DevExpress.XtraEditors;
using Foxoft.Models;
using Foxoft.Properties;
using System.Diagnostics;
using System.IO;

namespace Foxoft.AppCode.Service
{
    // Keep the original document and account for every recipient, even after form navigation.
    internal sealed class WhatsAppDocumentService(Guid documentHeaderId, string? currAccCode, string? messageType, string? imageFolder)
    {
        private readonly DcWhatsAppProviderSetting? apiSetting = new EfMethods().SelectEntityById<DcWhatsAppProviderSetting>(1);
        private readonly string? sender = Authorization.UserName;

        public async Task<bool> SendViaApiAsync(string number, MemoryStream image, string caption)
        {
            if (apiSetting == null || string.IsNullOrWhiteSpace(apiSetting.ServerUrl) ||
                string.IsNullOrWhiteSpace(apiSetting.InstanceName) || string.IsNullOrWhiteSpace(apiSetting.ApiKey))
            {
                XtraMessageBox.Show(Resources.Payment_ApiSettingsIncomplete);
                return false;
            }

            string receiver = number.Trim().Replace("+", "").Replace(" ", "");
            var log = new TrMessageLog
            {
                MessageLogId = Guid.NewGuid(),
                DocumentHeaderId = documentHeaderId,
                ReceiverPhoneNumber = receiver,
                ChannelCode = NotificationChannels.WhatsApp,
                MessageType = messageType,
                Message = caption,
                Sender = sender,
                CurrAccCode = currAccCode
            };

            if (!CreditService.HasEnoughWhatsAppBalance())
                log.LastError = Resources.Common_InsufficientBalance;
            else
            {
                try
                {
                    using var client = new EvolutionApiClient(apiSetting.ServerUrl, apiSetting.InstanceName, apiSetting.ApiKey);
                    await client.SendImageBase64Async(receiver, image, caption: caption);
                    log.IsSuccessful = true;
                }
                catch (Exception ex)
                {
                    log.LastError = ex.Message;
                }
            }

            log.LastTryDate = DateTime.Now;
            log.ImageFileName = SaveImage(image);
            try
            {
                using var db = new subContext();
                db.TrMessageLogs.Add(log);
                if (log.IsSuccessful)
                    db.TrCredits.Add(CreditService.CreateWhatsAppUsage(messageType, receiver));
                db.SaveChanges();
            }
            catch (Exception ex)
            {
                Debug.Print($"WhatsApp log save error: {ex.Message}");
            }

            if (log.IsSuccessful)
                MessageToastService.ShowSentToast(NotificationChannels.WhatsApp, receiver, caption, log.MessageLogId);
            else
                MessageToastService.ShowUnsentToast(NotificationChannels.WhatsApp, receiver, log.LastError, log.MessageLogId);

            return log.IsSuccessful;
        }

        private string? SaveImage(MemoryStream image)
        {
            try
            {
                string folder = CustomExtensions.CombinePath(imageFolder, "WhatsApp");
                if (string.IsNullOrWhiteSpace(folder))
                    return null;

                Directory.CreateDirectory(folder);
                string fileName = $"{Guid.NewGuid()}.png";
                File.WriteAllBytes(Path.Combine(folder, fileName), image.ToArray());
                return fileName;
            }
            catch (Exception ex)
            {
                Debug.Print($"WhatsApp image save error: {ex.Message}");
                return null;
            }
        }
    }
}
