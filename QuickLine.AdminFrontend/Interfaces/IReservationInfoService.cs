using System.Collections.Generic;
using System.Threading.Tasks;

namespace QuickLine.AdminFrontend.Interfaces;

public interface IReservationInfoService
{
    public Task<List<string>> FetchReservation();
}