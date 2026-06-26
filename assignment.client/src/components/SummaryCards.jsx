import { useEffect, useState } from "react";
import {
    FaDatabase,
    FaUsers,
    FaBox,
    FaCheckCircle
} from "react-icons/fa";

import { getSummary } from "../api/dashboardApi";

function SummaryCards({ refreshKey }) {

    const [summary, setSummary] = useState({
        totalRequests: 0,
        customerRequests: 0,
        itemRequests: 0,
        apiSuccess: 0
    });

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

    const successRate =
        summary.totalRequests === 0
            ? 0
            : (
                (summary.apiSuccess / summary.totalRequests) * 100
            ).toFixed(1);

    const cards = [

        {
            title: "Total Requests",
            value: summary.totalRequests,
            icon: <FaDatabase />,
            color: "#2563EB"
        },

        {
            title: "Customer APIs",
            value: summary.customerRequests,
            icon: <FaUsers />,
            color: "#16A34A"
        },

        {
            title: "Item APIs",
            value: summary.itemRequests,
            icon: <FaBox />,
            color: "#F59E0B"
        },

        {
            title: "Success Rate",
            value: `${successRate}%`,
            icon: <FaCheckCircle />,
            color: "#8B5CF6"
        }

    ];

    return (

        <div className="summary-grid">

            {
                cards.map((card, index) => (

                    <div
                        key={index}
                        className="summary-card"
                        style={{
                            background: `linear-gradient(135deg, ${card.color}, ${card.color}CC)`
                        }}
                    >

                        <div>

                            <div className="summary-title">

                                {card.title}

                            </div>

                            <div className="summary-value">

                                {card.value}

                            </div>

                        </div>

                        <div className="summary-icon">

                            {card.icon}

                        </div>

                    </div>

                ))
            }

        </div>

    );

}

export default SummaryCards;