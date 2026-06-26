import { useEffect, useState } from "react";
import { getSummary } from "../api/dashboardApi";

function DomainBreakdown() {

    const [summary, setSummary] = useState(null);

    useEffect(() => {

        loadSummary();

    }, []);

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

    return (

        <div className="card shadow-sm border-0 h-100">

            <div className="card-header bg-white">

                <h5 className="mb-0">

                    Domain Breakdown

                </h5>

            </div>

            <div className="card-body">

                <table className="table table-bordered align-middle">

                    <thead className="table-light">

                        <tr>

                            <th>Domain</th>

                            <th>Total Requests</th>

                            <th>API Success</th>

                            <th>Processing Success</th>

                        </tr>

                    </thead>

                    <tbody>

                        <tr>

                            <td>

                                Customer

                            </td>

                            <td>

                                {summary.customerRequests}

                            </td>

                            <td>

                                {summary.customerApiSuccess}

                            </td>

                            <td>

                                {summary.customerProcessed}

                            </td>

                        </tr>

                        <tr>

                            <td>

                                Item

                            </td>

                            <td>

                                {summary.itemRequests}

                            </td>

                            <td>

                                {summary.itemApiSuccess}

                            </td>

                            <td>

                                {summary.itemProcessed}

                            </td>

                        </tr>

                    </tbody>

                </table>

            </div>

        </div>

    );

}

export default DomainBreakdown;