using DocumentService.Application.Requests;
using DocumentService.Core.Enums;

namespace DocumentService.Core.Rules
{
    public class StatusChangePolicy
    {
        public static bool CanMove(RequestStatus currentStatus, RequestStatus newStatus)
        {
            if(currentStatus == newStatus)
            {
                return false;
            }

            return (currentStatus, newStatus) switch
            {
                (RequestStatus.New, RequestStatus.InProgress) => true,
                (RequestStatus.New, RequestStatus.Completed) => true,
                (RequestStatus.New, RequestStatus.Rejected) => true,
                (RequestStatus.New, RequestStatus.Cancelled) => true,

                (RequestStatus.InProgress, RequestStatus.Completed) => true,
                (RequestStatus.InProgress, RequestStatus.Rejected) => true,

                _ => false
            };

        }

    }
}
