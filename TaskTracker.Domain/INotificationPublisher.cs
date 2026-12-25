using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskTracker.Domain
{

    public interface INotificationPublisher
    {
        Task PublishAsync(string message);
    }
}
