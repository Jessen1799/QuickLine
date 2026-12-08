using System.Threading.Tasks;

namespace QuickLine.AdminFrontend.Interfaces;

public interface IQueueInfoService
{
    public Task FetchQueue();
}