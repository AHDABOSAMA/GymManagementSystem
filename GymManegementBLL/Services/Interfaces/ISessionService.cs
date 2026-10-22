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
    internal interface ISessionService
    {
        IEnumerable<SessionViewModel> GetAllSessions();
        SessionViewModel? GetSessionById(int sessionId);
        public bool CreateSession(CreateSessionViewModel CreateSession);
    }
}
