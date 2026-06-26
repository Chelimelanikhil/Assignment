import { useEffect, useState } from "react";
import {
    PieChart,
    Pie,
    Cell,
    Tooltip,
    Legend,
    ResponsiveContainer
} from "recharts";

import { FaCloudUploadAlt } from "react-icons/fa";
import { getSummary } from "../api/dashboardApi";

function ApiStatusChart({ refreshKey }) {

    const [data, setData] = useState([]);
    const [summary, setSummary] = useState(null);

    useEffect(() => {
        loadData();
    }, [refreshKey]);

    const loadData = async () => {

        try {

            const response = await getSummary();

            setSummary(response.data);

            setData([
                {
                    name: "Success",
                    value: response.data.apiSuccess,
                    color: "#22C55E"
                },
                {
                    name: "Failed",
                    value: response.data.apiFailure,
                    color: "#EF4444"
                }
            ]);

        }
        catch (error) {

            console.error(error);

        }

    };

    return (

        <div className="api-card">

            <div className="api-header">

                <div>

                    <h4>

                        <FaCloudUploadAlt className="me-2 text-primary" />

                        API Ingestion Status

                    </h4>

                    <small>

                        HTTP Response Overview

                    </small>

                </div>

            </div>

            <div className="status-summary">

                <div className="status-box success">

                    <span className="status-number">

                        {summary?.apiSuccess ?? 0}

                    </span>

                    <span>

                        Success

                    </span>

                </div>

                <div className="status-box error">

                    <span className="status-number">

                        {summary?.apiFailure ?? 0}

                    </span>

                    <span>

                        Failed

                    </span>

                </div>

            </div>

            <div className="pie-wrapper">

                <ResponsiveContainer
                    width="100%"
                    height={280}
                >

                    <PieChart>

                        <Pie
                            data={data}
                            dataKey="value"
                            nameKey="name"
                            innerRadius={70}
                            outerRadius={100}
                            paddingAngle={5}
                            label
                        >

                            {

                                data.map((entry, index) => (

                                    <Cell
                                        key={index}
                                        fill={entry.color}
                                    />

                                ))

                            }

                        </Pie>

                        <Tooltip />

                        <Legend />

                    </PieChart>

                </ResponsiveContainer>

            </div>

        </div>

    );

}

export default ApiStatusChart;