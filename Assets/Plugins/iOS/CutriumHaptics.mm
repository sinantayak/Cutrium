#import <UIKit/UIKit.h>

#if __has_feature(objc_arc)
#define CUTRIUM_AUTORELEASE(value) (value)
#else
#define CUTRIUM_AUTORELEASE(value) [(value) autorelease]
#endif

static void CutriumPlayImpact(UIImpactFeedbackStyle style)
{
    UIImpactFeedbackGenerator *generator = CUTRIUM_AUTORELEASE(
        [[UIImpactFeedbackGenerator alloc] initWithStyle:style]);
    [generator prepare];
    [generator impactOccurred];
}

static void CutriumPlayNotification(
    UINotificationFeedbackType notificationType)
{
    UINotificationFeedbackGenerator *generator = CUTRIUM_AUTORELEASE(
        [[UINotificationFeedbackGenerator alloc] init]);
    [generator prepare];
    [generator notificationOccurred:notificationType];
}

static void CutriumPlaySelection(void)
{
    UISelectionFeedbackGenerator *generator = CUTRIUM_AUTORELEASE(
        [[UISelectionFeedbackGenerator alloc] init]);
    [generator prepare];
    [generator selectionChanged];
}

extern "C" void Cutrium_PlayHaptic(int cue)
{
    dispatch_async(dispatch_get_main_queue(), ^{
        @autoreleasepool
        {
            switch (cue)
            {
                case 0: // BarrierLock
                    CutriumPlayImpact(UIImpactFeedbackStyleMedium);
                    break;
                case 1: // BarrierBreak
                    CutriumPlayNotification(
                        UINotificationFeedbackTypeWarning);
                    break;
                case 2: // LargeCapture
                    CutriumPlayImpact(UIImpactFeedbackStyleHeavy);
                    break;
                case 3: // NearMiss
                    CutriumPlayImpact(UIImpactFeedbackStyleSoft);
                    break;
                case 4: // LevelComplete
                    CutriumPlayNotification(
                        UINotificationFeedbackTypeSuccess);
                    break;
                case 5: // Ui
                default:
                    CutriumPlaySelection();
                    break;
            }
        }
    });
}
