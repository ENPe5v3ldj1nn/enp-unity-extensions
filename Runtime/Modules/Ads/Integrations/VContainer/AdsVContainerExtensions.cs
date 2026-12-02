using VContainer;

namespace ENP.UnityExtensions.Ads
{
    public static class AdsVContainerExtensions
    {
        public static void RegisterAdsModule(this IContainerBuilder builder, AdsConfig config)
        {
            builder.RegisterInstance(config);

            builder.Register<AdAnalyticsService>(Lifetime.Singleton);
            builder.Register<AdThrottleService>(Lifetime.Singleton);
            builder.Register<ConsentService>(Lifetime.Singleton);
            builder.Register<AdMobService>(Lifetime.Singleton);
            builder.Register(_ => new IosAttAuthorizationRequester(), Lifetime.Singleton);
            builder.Register<AdReadinessCoordinator>(Lifetime.Singleton);
        }
    }
}
