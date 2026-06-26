import { useEffect, useState } from "react";
import { getSummary } from "../api/dashboardApi";

function SummaryCards() {

    const [summary, setSummary] = useState({
        totalRequests: 0,
        customerRequests: 0,
        itemRequests: 0,
        apiSuccess: 0
    });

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

    const successRate =
        summary.totalRequests === 0
            ? 0
            : (
                (summary.apiSuccess / summary.totalRequests) * 100
            ).toFixed(2);

    return (

        <div className="row">

            <div className="col-md-3">

                <div className="card">

                    <div className="card-body">

                        <h6>Total Requests</h6>

                        <h2>{summary.totalRequests}</h2>

                    </div>

                </div>

            </div>

            <div className="col-md-3">

                <div className="card">

                    <div className="card-body">

                        <h6>Customer Requests</h6>

                        <h2>{summary.customerRequests}</h2>

                    </div>

                </div>

            </div>

            <div className="col-md-3">

                <div className="card">

                    <div className="card-body">

                        <h6>Item Requests</h6>

                        <h2>{summary.itemRequests}</h2>

                    </div>

                </div>

            </div>

            <div className="col-md-3">

                <div className="card">

                    <div className="card-body">

                        <h6>API Success Rate</h6>

                        <h2>{successRate}%</h2>

                    </div>

                </div>

            </div>

        </div>

    );

}

export default SummaryCards;