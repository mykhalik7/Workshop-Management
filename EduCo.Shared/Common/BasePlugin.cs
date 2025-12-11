using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Extensions;
using System;

namespace EduCo.Shared.Common
{
    public abstract class BasePlugin : IPlugin
    {
        private readonly string _messageName;
        protected BasePlugin(string messageName)
        {
            _messageName = messageName;
        }
        public void Execute(IServiceProvider serviceProvider)
        {
            var tracer = serviceProvider.Get<ITracingService>();
            var context = serviceProvider.Get<IPluginExecutionContext>();
            var serviceFactory = serviceProvider.Get<IOrganizationServiceFactory>();
            var service = serviceFactory.CreateOrganizationService(context.UserId);
            try
            {
                // Validate message
                if (!context.MessageName.Equals(_messageName, StringComparison.OrdinalIgnoreCase))
                {
                    tracer.Trace($"Skipping: expected '{_messageName}', actual '{context.MessageName}'.");
                    return;
                }
                ExecuteInternal(serviceProvider, service, context, tracer);
            }
            catch (Exception ex)
            {
                tracer.Trace($"Plugin Error: {ex}");
                throw new InvalidPluginExecutionException($"EduCo plugin error: {ex.Message}", ex);
            }
        }
        protected abstract void ExecuteInternal(
            IServiceProvider serviceProvider,
            IOrganizationService service,
            IPluginExecutionContext context,
            ITracingService tracer);
    }
}
