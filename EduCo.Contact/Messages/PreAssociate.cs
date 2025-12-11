using EduCo.Shared.Common;
using Microsoft.Xrm.Sdk;
using System;

namespace EduCo.Contact.Messages
{
    public class PreAssociate : BasePlugin
    {
        public PreAssociate() : base("Associate") { }
        protected override void ExecuteInternal(
            IServiceProvider serviceProvider,
            IOrganizationService service,
            IPluginExecutionContext context,
            ITracingService tracer)
        {
            if (!(context.InputParameters["Relationship"] is Relationship relationship))
            {
                tracer.Trace("Relationship parameter missing.");
                return;
            }
            if (!(context.InputParameters["Target"] is EntityReference primaryEntity))
            {
                tracer.Trace("Primary entity reference missing.");
                return;
            }
            tracer.Trace("Executing PreAssociate: AddParticipantsToWorkshop");
            var provider = new Shared.EntityProviders.ContactProvider(service);
            provider.AddParticipantsToWorkshop(relationship, primaryEntity);
        }
    }
}
