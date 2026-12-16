using DevExpress.Utils.Animation;
using DevExpress.XtraLayout;
using DevExpress.XtraLayout.Utils;

namespace Foxoft.AppCode;

internal static class LayoutControlAnimator
{
    public static void SetVisibilityWithAnimation(this LayoutControl layout, TransitionManager manager, bool animate,
        params (LayoutControlItem Item, LayoutVisibility Visibility)[] changes)
    {
        if (changes.All(change => change.Item.Visibility == change.Visibility))
            return;

        bool startTransition = animate && !manager.IsTransition;
        if (startTransition)
            manager.StartTransition(layout);

        try
        {
            foreach (var (item, visibility) in changes)
                item.Visibility = visibility;
        }
        finally
        {
            if (startTransition)
                manager.EndTransition();
        }
    }
}
