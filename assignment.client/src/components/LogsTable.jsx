import { useMemo, useEffect, useState } from "react";
import { FaEye, FaSearch } from "react-icons/fa";
import RequestModal from "./RequestModal";
import {
    getCustomerLogs,
    getItemLogs,
    getLogDetails,
    postCustomer,
    postItem
} from "../api/dashboardApi";
import JsonEditorModal from "./JsonEditorModal";
import { FaPlus, FaUsers, FaBoxOpen } from "react-icons/fa";

function LogsTable({ refreshKey, onRefresh }) {

    const [filter, setFilter] = useState("All");
    const [search, setSearch] = useState("");
    const [selectedLog, setSelectedLog] = useState(null);
    const [showCustomerEditor, setShowCustomerEditor] = useState(false);

    const [showItemEditor, setShowItemEditor] = useState(false);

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

        <div className="logs-card">

               <div className="logs-header">

                   <div>

                       <h3>

                           Request Logs

                       </h3>

                       <small>

                           Customer & Item API Requests

                       </small>

                   </div>


                   <div className="logs-buttons">

                       <button
                           className="customer-btn"
                           onClick={() => setShowCustomerEditor(true)}
                       >

                           <FaPlus />

                           <FaUsers />

                           <span>New Customer</span>

                       </button>

                       <button
                           className="item-btn"
                           onClick={() => setShowItemEditor(true)}
                       >

                           <FaPlus />

                           <FaBoxOpen />

                           <span>New Item</span>

                       </button>

                   </div>

               </div>

               <div className="logs-toolbar d-flex gap-4">

                   <div className="search-box">

                       <FaSearch />

                       <input
                           type="text"
                           placeholder="Search Reference ID..."
                           value={search}
                           onChange={(e) => setSearch(e.target.value)}
                       />

                   </div>

                   <select
                       className="filter-dropdown"
                       value={filter}
                       onChange={(e) => setFilter(e.target.value)}
                   >

                       <option>All</option>
                       <option>Customer</option>
                       <option>Item</option>

                   </select>

               </div>

            <div className="table-responsive">

                <table className="logs-table">

                    <thead>

                        <tr>

                            <th>Reference ID</th>

                            <th>Domain</th>

                            <th>Date</th>

                            <th>API</th>

                            <th>Validation</th>

                            <th>Status</th>

                            <th></th>

                        </tr>

                    </thead>

                    <tbody>

                        {

                            filteredLogs.map(log=>(

                                <tr key={log.referenceId}>

                                    <td>

                                        <span className="reference">

                                            {log.referenceId}

                                        </span>

                                    </td>

                                    <td>

                                        <span className={
                                            log.domain==="Customer"
                                            ?
                                            "domain customer"
                                            :
                                            "domain item"
                                        }>

                                            {log.domain}

                                        </span>

                                    </td>

                                    <td>

                                        {new Date(log.requestTime)
                                        .toLocaleDateString("en-GB")}

                                    </td>

                                    <td>

                                        {

                                            log.httpStatus


                                        }

                                    </td>

                                    <td>

                                        {

                                            log.validationDetails

                                            ?

                                            <span className="validation-error">

                                                {log.validationDetails}

                                            </span>

                                            :

                                            <span className="validation-ok">

                                                No Errors

                                            </span>

                                        }

                                    </td>

                                    <td>

                                        {

                                            log.processStatus


                                        }

                                    </td>

                                    <td>

                                        <button
                                            className="view-button"
                                            onClick={() =>
                                                openDetails(log.referenceId)
                                            }
                                        >

                                            <FaEye/>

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
           <JsonEditorModal

               title="New Customer Request"

               open={showCustomerEditor}

               onClose={() => setShowCustomerEditor(false)}

               onSubmit={async (payload) => {

                   await postCustomer(payload);

                   loadLogs();
                   onRefresh();

               }}

           />

           <JsonEditorModal

               title="New Item Request"

               open={showItemEditor}

               onClose={() => setShowItemEditor(false)}

               onSubmit={async (payload) => {
                   console.log(payload);
                   await postItem(payload);

                   loadLogs();
                   onRefresh();
               }}

           />

    </>

);

}

export default LogsTable;