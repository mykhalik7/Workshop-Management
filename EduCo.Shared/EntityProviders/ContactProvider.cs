using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Query;
using EduCo.Shared.Models;
using System;

namespace EduCo.Shared.EntityProviders
{
    public class ContactProvider
    {
        private IOrganizationService service;

        public ContactProvider(IOrganizationService service)
        {
            this.service = service;
        }

        public void AddParticipantsToWorkshop(Relationship relationship, EntityReference workshopRef)
        {
            if (relationship.SchemaName != WorkshopModel.ContactWorkshopRelationship)
            {
                return;
            }

            var workshopData = service.Retrieve(WorkshopModel.LogicalName, workshopRef.Id,
                new ColumnSet(WorkshopModel.MaxParticipants, WorkshopModel.CurrentParticipants));

            var currentParticipants = workshopData.GetAttributeValue<int>(WorkshopModel.CurrentParticipants);
            var maxParticipants = workshopData.GetAttributeValue<int>(WorkshopModel.MaxParticipants);

            if (currentParticipants + 1 > maxParticipants && maxParticipants != 0)
            {
                throw new Exception("Max Participants for current Workshop is reached " +
                    "Please choose another Workshop from Nearby Workshops");
            }

            service.Update(
            new Entity(WorkshopModel.LogicalName, workshopRef.Id)
            {
                [WorkshopModel.CurrentParticipants] = currentParticipants + 1
            });

        }

        public void RemoveParticipantsFromWorkshop(Relationship relationship, EntityReference workshopRef)
        {
            if (relationship.SchemaName != WorkshopModel.ContactWorkshopRelationship)
            {
                return;
            }

            var workshopData = service.Retrieve(WorkshopModel.LogicalName, workshopRef.Id,
               new ColumnSet(WorkshopModel.CurrentParticipants));

            var currentParticipants = workshopData.GetAttributeValue<int>(WorkshopModel.CurrentParticipants);

            if (currentParticipants > 0)
            {
                service.Update(
                new Entity(WorkshopModel.LogicalName, workshopRef.Id)
                {
                    [WorkshopModel.CurrentParticipants] = currentParticipants - 1
                });
            }
        }
    }
}
