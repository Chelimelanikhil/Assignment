namespace Assignment.Server.DTOs.Dashboard
{
    public class DashboardSummaryDto
    {
        public int TotalRequests { get; set; }

        public int CustomerRequests { get; set; }

        public int ItemRequests { get; set; }

        public int ApiSuccess { get; set; }

        public int ApiFailure { get; set; }

        public int Pending { get; set; }

        public int Processed { get; set; }

        public int Error { get; set; }

        // Domain Breakdown
        public int CustomerApiSuccess { get; set; }

        public int CustomerProcessed { get; set; }

        public int ItemApiSuccess { get; set; }

        public int ItemProcessed { get; set; }
    }
}