import { useEffect, useState } from "react";
import {
    BarChart,
    Bar,
    XAxis,
    YAxis,
    Tooltip,
    CartesianGrid,
    ResponsiveContainer
} from "recharts";

import { getSummary } from "../api/dashboardApi";

function ProcessingStatusChart() {

    const [data, setData] = useState([]);

    useEffect(() => {
        loadData();
    }, []);

    const loadData = async () => {
        try {

            const response = await getSummary();

            setData([
                {
                    status: "Processed",
                    value: response.data.processed
                },
                {
                    status: "Pending",
                    value: response.data.pending
                },
                {
                    status: "Error",
                    value: response.data.error
                }
            ]);

        } catch (error) {
            console.error(error);
        }
    };

    return (

        <div className="card shadow-sm border-0">

            <div className="card-header bg-white">

                <h5 className="mb-0">
                    Processing Status Matrix
                </h5>

            </div>

            <div className="card-body">

                <ResponsiveContainer
                    width="100%"
                    height={300}
                >

                    <BarChart data={data}>

                        <CartesianGrid strokeDasharray="3 3" />

                        <XAxis dataKey="status" />

                        <YAxis />

                        <Tooltip />

                        <Bar
                            dataKey="value"
                            fill="#0d6efd"
                        />

                    </BarChart>

                </ResponsiveContainer>

            </div>

        </div>

    );

}

export default ProcessingStatusChart;