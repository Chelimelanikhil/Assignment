import Header from "../components/Header";
import SummaryCards from "../components/SummaryCards";
import DomainBreakdown from "../components/DomainBreakdown";
import ApiStatusChart from "../components/ApiStatusChart";
import ProcessingChart from "../components/ProcessingChart";
import LogsTable from "../components/LogsTable";

function Dashboard() {
    return (
        <div className="container-fluid p-4">

            <Header />

            <SummaryCards />

            <div className="row mt-4">

                <div className="col-lg-6">
                    <DomainBreakdown />
                </div>

                <div className="col-lg-6">
                    <ApiStatusChart />
                </div>

            </div>

            <div className="mt-4">
                <ProcessingChart />
            </div>

            <div className="mt-4">
                <LogsTable />
            </div>

        </div>
    );
}

export default Dashboard;