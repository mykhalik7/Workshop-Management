using EduCo.Shared.Common;
using Microsoft.Xrm.Sdk;
using System;

namespace EduCo.Contact.Messages
{
    public class PostDissociate : BasePlugin
    {
        public PostDissociate() : base("Disassociate") { }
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
            tracer.Trace("Executing PostDissociate: RemoveParticipantsFromWorkshop");
            var provider = new Shared.EntityProviders.ContactProvider(service);
            provider.RemoveParticipantsFromWorkshop(relationship, primaryEntity);
        }
    }
}
