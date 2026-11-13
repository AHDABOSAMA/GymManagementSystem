using GymManagementSystemBLL.ViewModels.SessionViewModels;
using GymManegementBLL.ViewModels.SessionViewModels;
using GymManegementDAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManegementBLL.Services.Interfaces
{
    public interface ISessionService
    {
        IEnumerable<SessionViewModel> GetAllSessions();
        SessionViewModel? GetSessionById(int sessionId);
        bool CreateSession(CreateSessionViewModel CreateSession);
        UpdateSessionViewModel? GetSessionToUpdate(int sessionId); 
        bool UpdateSession(UpdateSessionViewModel UpdatedSession,  int sessionId);
        bool RemoveSession(int sessionId);


        IEnumerable<TrainerSelectViewModel> GetTrainersForDropDown();
        IEnumerable<CategorySelectViewModel> GetCategoriesForDropDown();
    }
}
