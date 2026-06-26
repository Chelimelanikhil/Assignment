import { useEffect, useState } from "react";
import {
    PieChart,
    Pie,
    Cell,
    Tooltip,
    Legend,
    ResponsiveContainer
} from "recharts";

import { getSummary } from "../api/dashboardApi";

function ApiStatusChart() {

    const [data, setData] = useState([]);

    useEffect(() => {
        loadData();
    }, []);

    const loadData = async () => {

        try {

            const response = await getSummary();

            setData([
                {
                    name: "Success (202)",
                    value: response.data.apiSuccess
                },
                {
                    name: "Failure (400)",
                    value: response.data.apiFailure
                }
            ]);

        }
        catch (error) {

            console.error(error);

        }

    };

    const COLORS = ["#198754", "#dc3545"];

    return (

        <div className="card shadow-sm border-0">

            <div className="card-header bg-white">

                <h5 className="mb-0">
                    Ingestion Status Matrix
                </h5>

            </div>

            <div className="card-body">

                <ResponsiveContainer
                    width="100%"
                    height={300}
                >

                    <PieChart>

                        <Pie
                            data={data}
                            dataKey="value"
                            nameKey="name"
                            cx="50%"
                            cy="50%"
                            outerRadius={90}
                            label
                        >

                            {
                                data.map((entry, index) => (

                                    <Cell
                                        key={index}
                                        fill={COLORS[index]}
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