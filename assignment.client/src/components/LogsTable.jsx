import { useMemo, useEffect, useState } from "react";
import { FaEye, FaSearch } from "react-icons/fa";
import RequestModal from "./RequestModal";
import {
    getCustomerLogs,
    getItemLogs
} from "../api/dashboardApi";
import { getLogDetails } from "../api/dashboardApi";

function LogsTable() {

    const [filter, setFilter] = useState("All");
    const [search, setSearch] = useState("");
    const [selectedLog, setSelectedLog] = useState(null);

    const [logs, setLogs] = useState([]);

    useEffect(() => {

        loadLogs();

    }, [filter]);
    const loadLogs = async () => {

        try {

            if (filter === "Customer") {

                const response = await getCustomerLogs();

                setLogs(response.data);

            }
            else if (filter === "Item") {

                const response = await getItemLogs();

                setLogs(response.data);

            }
            else {

                const customers =
                    await getCustomerLogs();

                const items =
                    await getItemLogs();

                setLogs([
                    ...customers.data,
                    ...items.data
                ]);

            }

        }
        catch (error) {

            console.error(error);

        }

    };


    const filteredLogs = useMemo(() => {

        return logs.filter(x => {

            const domain =
                filter === "All" ||
                x.domain === filter;

            const keyword =
                x.referenceId
                    .toLowerCase()
                    .includes(search.toLowerCase());

            return domain && keyword;

        });

    }, [logs, filter, search]);

    const openDetails = async (id) => {

        try {

            const response =
                await getLogDetails(id);

            setSelectedLog(response.data);

        }
        catch (error) {

            console.error(error);

        }

    };
    console.log(logs);

    return (

        <>

            <div className="card shadow-sm border-0">

                <div className="card-header bg-white">

                    <div className="row align-items-center">

                        <div className="col-md-3">

                            <h5 className="mb-0">

                                Request Logs

                            </h5>

                        </div>

                        <div className="col-md-3">

                            <select
                                className="form-select"
                                value={filter}
                                onChange={(e) =>
                                    setFilter(e.target.value)
                                }
                            >

                                <option>All</option>

                                <option>Customer</option>

                                <option>Item</option>

                            </select>

                        </div>

                        <div className="col-md-6">

                            <div className="input-group">

                                <span className="input-group-text">

                                    <FaSearch />

                                </span>

                                <input
                                    type="text"
                                    className="form-control"
                                    placeholder="Search Reference ID..."
                                    value={search}
                                    onChange={(e) =>
                                        setSearch(e.target.value)
                                    }
                                />

                            </div>

                        </div>

                    </div>

                </div>

                <div className="card-body table-responsive">

                    <table className="table table-hover align-middle">

                        <thead className="table-light">

                            <tr>

                                <th>Reference ID</th>

                                <th>Domain</th>

                                <th>Received Time</th>

                                <th>API Status</th>

                                <th>Validation</th>

                                <th>Processing</th>

                                <th>Raw Request</th>

                            </tr>

                        </thead>

                        <tbody>

                            {

                                filteredLogs.map(log => (

                                    <tr
                                        key={log.referenceId}
                                    >

                                        <td>

                                            {log.referenceId}

                                        </td>

                                        <td>

                                            {log.domain}

                                        </td>

                                        <td>

                                            {new Date(log.requestTime).toLocaleDateString("en-GB")}

                                        </td>

                                        <td>

                                            {
                                                log.apiStatus === 202 ?

                                                    <span className="badge bg-success">

                                                        202

                                                    </span>

                                                    :

                                                    <span className="badge bg-danger">

                                                        400

                                                    </span>

                                            }

                                        </td>

                                        <td>

                                           
                                                {log.validationDetails ?? "N/A"}

                                        </td>

                                        <td>

                                            {

                                                log.processingStatus === "PROCESSED" ?

                                                    <span className="badge bg-success">

                                                        PROCESSED

                                                    </span>

                                                    :

                                                    log.processingStatus === "PENDING" ?

                                                        <span className="badge bg-warning text-dark">

                                                            PENDING

                                                        </span>

                                                        :

                                                        <span className="badge bg-danger">

                                                            ERROR

                                                        </span>

                                            }

                                        </td>

                                        <td>

                                            <button
                                                className="btn btn-outline-primary btn-sm"
                                                onClick={() => openDetails(log.referenceId)}
                                            >

                                                <FaEye />

                                                {" "}View

                                            </button>

                                        </td>

                                    </tr>

                                ))

                            }

                        </tbody>

                    </table>

                </div>

            </div>

            <RequestModal
                data={selectedLog}
                onClose={() =>
                    setSelectedLog(null)
                }
            />

        </>

    );

}

export default LogsTable;