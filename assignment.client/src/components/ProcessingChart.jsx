import { useEffect, useState } from "react";
import {
    BarChart,
    Bar,
    XAxis,
    YAxis,
    Tooltip,
    ResponsiveContainer,
    Cell
} from "recharts";
import { FaTasks } from "react-icons/fa";
import { getSummary } from "../api/dashboardApi";

function ProcessingStatusChart({ refreshKey }) {

    const [data, setData] = useState([]);

    useEffect(() => {
        loadData();
    }, [refreshKey]);

    const loadData = async () => {

        try {

            const response = await getSummary();

            setData([
                {
                    status: "Processed",
                    value: response.data.processed,
                    color: "#22C55E"
                },
                {
                    status: "Pending",
                    value: response.data.pending,
                    color: "#F59E0B"
                },
                {
                    status: "Error",
                    value: response.data.error,
                    color: "#EF4444"
                }
            ]);

        }
        catch (error) {

            console.error(error);

        }

    };

    return (

        <div className="processing-card">

            <div className="processing-header">

                <div>

                    <h4>

                        <FaTasks className="me-2 text-primary" />

                        Processing Status

                    </h4>

                    <small>

                        Background Job Execution

                    </small>

                </div>

            </div>

            <div className="processing-chart">

                <ResponsiveContainer
                    width="100%"
                    height={320}
                >

                    <BarChart
                        data={data}
                    >

                        <XAxis
                            dataKey="status"
                            tick={{
                                fontSize: 14
                            }}
                        />

                        <YAxis
                            allowDecimals={false}
                        />

                        <Tooltip
                            cursor={{
                                fill: "#f3f4f6"
                            }}
                        />

                        <Bar
                            dataKey="value"
                            radius={[10, 10, 0, 0]}
                        >

                            {

                                data.map((entry, index) => (

                                    <Cell
                                        key={index}
                                        fill={entry.color}
                                    />

                                ))

                            }

                        </Bar>

                    </BarChart>

                </ResponsiveContainer>

            </div>

        </div>

    );

}

export default ProcessingStatusChart;