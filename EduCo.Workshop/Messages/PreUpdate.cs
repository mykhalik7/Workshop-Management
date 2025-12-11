using EduCo.Shared.Common;
using Microsoft.Xrm.Sdk;
using System;

namespace EduCo.Workshop.Messages
{
    public class PreUpdate : BasePlugin
    {
        public PreUpdate() : base("Update") { }
        protected override void ExecuteInternal(
            IServiceProvider serviceProvider,
            IOrganizationService service,
            IPluginExecutionContext context,
            ITracingService tracer)
        {
            if (!(context.InputParameters["Target"] is Entity target))
            {
                tracer.Trace("Target entity is missing.");
                return;
            }
            tracer.Trace("Executing PreUpdate: FindNearbyWorkshops");
            var provider = new Shared.EntityProviders.WorkshopProvider(service);
            provider.FindNearbyWorkshops(target);
        }
    }
}
