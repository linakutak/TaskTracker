using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using TaskTracker.Domain;

namespace TaskTracker.Infrastructure
{
    public class LogNotificationPublisher(ILogger<LogNotificationPublisher> logger)
    : INotificationPublisher
    {
        public Task PublishAsync(string message)
        {
            logger.LogInformation("Notification: {Message}", message);
            return Task.CompletedTask;
        }
    }
}
