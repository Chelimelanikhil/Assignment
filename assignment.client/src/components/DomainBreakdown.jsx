import { useEffect, useState } from "react";
import { getSummary } from "../api/dashboardApi";
import { FaUsers, FaBoxOpen } from "react-icons/fa";

function DomainBreakdown({ refreshKey }) {

    const [summary, setSummary] = useState(null);

    useEffect(() => {
        loadSummary();
    }, [refreshKey]);

    const loadSummary = async () => {

        try {

            const response = await getSummary();

            setSummary(response.data);

        }
        catch (error) {

            console.error(error);

        }

    };

    if (!summary)
        return null;

    const customerApi =
        summary.customerRequests === 0
            ? 0
            : ((summary.customerApiSuccess / summary.customerRequests) * 100).toFixed(0);

    const customerProcess =
        summary.customerRequests === 0
            ? 0
            : ((summary.customerProcessed / summary.customerRequests) * 100).toFixed(0);

    const itemApi =
        summary.itemRequests === 0
            ? 0
            : ((summary.itemApiSuccess / summary.itemRequests) * 100).toFixed(0);

    const itemProcess =
        summary.itemRequests === 0
            ? 0
            : ((summary.itemProcessed / summary.itemRequests) * 100).toFixed(0);

    return (

        <div className="domain-card">

            <div className="card-header-custom">

                <h4>Domain Performance</h4>

            </div>

            <div className="domain-section">

                <div className="domain-title">

                    <FaUsers className="domain-icon customer" />

                    <div>

                        <h5>Customer APIs</h5>

                        <small>{summary.customerRequests} Requests</small>

                    </div>

                </div>

                <div className="metric">

                    <div className="metric-header">

                        <span>API Success</span>

                        <span>{customerApi}%</span>

                    </div>

                    <div className="progress">

                        <div
                            className="progress-bar bg-success"
                            style={{ width: `${customerApi}%` }}
                        />

                    </div>

                </div>

                <div className="metric">

                    <div className="metric-header">

                        <span>Processing Success</span>

                        <span>{customerProcess}%</span>

                    </div>

                    <div className="progress">

                        <div
                            className="progress-bar bg-primary"
                            style={{ width: `${customerProcess}%` }}
                        />

                    </div>

                </div>

            </div>

            <hr />

            <div className="domain-section">

                <div className="domain-title">

                    <FaBoxOpen className="domain-icon item" />

                    <div>

                        <h5>Item APIs</h5>

                        <small>{summary.itemRequests} Requests</small>

                    </div>

                </div>

                <div className="metric">

                    <div className="metric-header">

                        <span>API Success</span>

                        <span>{itemApi}%</span>

                    </div>

                    <div className="progress">

                        <div
                            className="progress-bar bg-warning"
                            style={{ width: `${itemApi}%` }}
                        />

                    </div>

                </div>

                <div className="metric">

                    <div className="metric-header">

                        <span>Processing Success</span>

                        <span>{itemProcess}%</span>

                    </div>

                    <div className="progress">

                        <div
                            className="progress-bar bg-info"
                            style={{ width: `${itemProcess}%` }}
                        />

                    </div>

                </div>

            </div>

        </div>

    );

}

export default DomainBreakdown;