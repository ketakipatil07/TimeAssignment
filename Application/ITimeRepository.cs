using TimeAssignmentAPI.Domain;

namespace TimeAssignmentAPI.Application
{
    public interface ITimeRepository
    {
        //Task<List<string>> GetTime(TimeRequest request);
        Task<List<string>> GetTimePlain(TimeRequest request);
        Task<List<string>> GetTimeEncrypted(TimeRequest request);
    }
}
