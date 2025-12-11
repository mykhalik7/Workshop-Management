using EduCo.Shared.Models;
using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Query;
using System;

namespace EduCo.Shared.EntityProviders
{
    public class WorkshopProvider
    {
        private IOrganizationService service;

        public WorkshopProvider(IOrganizationService service)
        {
            this.service = service;
        }

        public void FindNearbyWorkshops(Entity targetWorkshop)
        {
            var targetWorkshopDate = targetWorkshop.GetAttributeValue<DateTime>(WorkshopModel.Date);

            if (targetWorkshopDate == default)
            {
                return;
            }

            int pageNumber = 1;
            string pagingCookie = null;
            EntityCollection results;
            string listOfNearbyWorkshops = null;

            var query = new QueryExpression(WorkshopModel.LogicalName)
            {
                ColumnSet = new ColumnSet(WorkshopModel.WorkshopName),
                Criteria =
                {
                    FilterOperator = LogicalOperator.And,
                    Conditions =
                    {
                        new ConditionExpression(WorkshopModel.Date, ConditionOperator.GreaterEqual, targetWorkshopDate),
                        new ConditionExpression(WorkshopModel.Date, ConditionOperator.LessEqual, targetWorkshopDate.AddDays(7)),
                    }
                },
                PageInfo =
                {
                    Count = 5000,
                    PageNumber = pageNumber,
                    PagingCookie = pagingCookie
                }
            };

            do
            {
                results = service.RetrieveMultiple(query);

                foreach (var workshop in results.Entities)
                {
                    listOfNearbyWorkshops += $"{workshop.GetAttributeValue<string>(WorkshopModel.WorkshopName)} \r\n";
                }

                query.PageInfo.PageNumber = pageNumber + 1;
                pagingCookie = results.PagingCookie;

            } while (results.MoreRecords);

            targetWorkshop[WorkshopModel.NearbyWorkshops] = listOfNearbyWorkshops;
        }

    }
}
