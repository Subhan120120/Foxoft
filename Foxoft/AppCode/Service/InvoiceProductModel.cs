using System.Text.RegularExpressions;

namespace Foxoft.AppCode.Service
{
    internal readonly partial record struct InvoiceProductModel(string Text, string Full, string Base)
    {
        // A measurement such as 1200W or a short stock code should not veto name matching.
        public bool IsDistinctive => Base.Length >= 5 && Base.Count(char.IsLetter) >= 2 && LetterThenDigit().IsMatch(Base);

        [GeneratedRegex(@"[\p{L}0-9]+(?:\s*[.\p{Pd}_/]\s*[\p{L}0-9]+)*")]
        private static partial Regex ModelTokens();

        [GeneratedRegex(@"\p{L}[0-9]")]
        private static partial Regex LetterThenDigit();

        private static string Normalize(string value) =>
            new string(value.Where(char.IsLetterOrDigit).ToArray()).ToUpperInvariant();

        public static InvoiceProductModel? Find(string? text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return null;

            InvoiceProductModel? best = null;
            foreach (Match token in ModelTokens().Matches(text))
            {
                string raw = token.Value;
                if (raw.Length < 4 || !raw.Any(char.IsDigit) || !raw.Any(char.IsLetter))
                    continue;

                string full = Normalize(raw);
                int dot = raw.IndexOf('.');
                var model = new InvoiceProductModel(raw, full, dot > 0 ? Normalize(raw[..dot]) : full);
                if (best is not { } current || (model.IsDistinctive, full.Length).CompareTo((current.IsDistinctive, current.Full.Length)) > 0)
                    best = model;
            }
            return best;
        }

        // OCR may put the model in the name, in the code field, or in both.
        public static (string? Name, InvoiceProductModel? Model) Resolve(string? name, string? code)
        {
            var namedModel = Find(name);
            if (Find(code) is not { IsDistinctive: true } codedModel)
                return (name, namedModel);
            if (string.IsNullOrWhiteSpace(name))
                return (codedModel.Text, codedModel);
            if (namedModel is { } printed && printed.Full.Contains(codedModel.Full))
                return (name, printed);
            if (Normalize(name).Contains(codedModel.Full))
                return (name, codedModel);

            if (namedModel is { IsDistinctive: true } existing)
            {
                // Restore a missing suffix, but never replace a model with an unrelated supplier SKU.
                if (existing.Full != codedModel.Base)
                    return (name, existing);
                return (name.Replace(existing.Text, codedModel.Text, StringComparison.Ordinal), codedModel);
            }

            return ($"{codedModel.Text} {name}", codedModel);
        }
    }
}
