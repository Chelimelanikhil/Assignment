import { useState } from "react";

import Header from "../components/Header";
import SummaryCards from "../components/SummaryCards";
import DomainBreakdown from "../components/DomainBreakdown";
import ApiStatusChart from "../components/ApiStatusChart";
import ProcessingChart from "../components/ProcessingChart";
import LogsTable from "../components/LogsTable";

function Dashboard() {

    const [refreshKey, setRefreshKey] = useState(0);

    const refreshDashboard = () => {

        setRefreshKey(prev => prev + 1);

    };

    return (

        <div className="container-fluid p-4">

            <Header />

            <SummaryCards refreshKey={refreshKey} />

            <div className="row mt-4">

                <div className="col-lg-6">

                    <DomainBreakdown refreshKey={refreshKey} />

                </div>

                <div className="col-lg-6">

                    <ApiStatusChart refreshKey={refreshKey} />

                </div>

            </div>

            <div className="mt-4">

                <ProcessingChart refreshKey={refreshKey} />

            </div>

            <div className="mt-4">

                <LogsTable
                    refreshKey={refreshKey}
                    onRefresh={refreshDashboard}
                />

            </div>

        </div>

    );

}

export default Dashboard;