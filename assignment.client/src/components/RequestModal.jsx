import {
    FaTimes,
    FaFileCode,
    FaDatabase,
    FaCalendarAlt
} from "react-icons/fa";

function RequestModal({ data, onClose }) {

    if (!data) return null;

    return (

        <div className="custom-modal-overlay">

            <div className="custom-modal">

                <div className="custom-modal-header">

                    <div>

                        <h3>

                            <FaFileCode className="me-2 text-primary" />

                            Request Details

                        </h3>

                        <small>

                            Raw API Request Payload

                        </small>

                    </div>

                    <button
                        className="close-modal-btn"
                        onClick={onClose}
                    >

                        <FaTimes />

                    </button>

                </div>

                <div className="modal-summary">

                    <div className="summary-item">

                        <FaDatabase className="text-primary" />

                        <div>

                            <span>Reference ID</span>

                            <strong>

                                {data.referenceId}

                            </strong>

                        </div>

                    </div>

                    <div className="summary-item">

                        <FaCalendarAlt className="text-success" />

                        <div>

                            <span>Domain</span>

                            <strong>

                                {data.domain}

                            </strong>

                        </div>

                    </div>

                </div>

                <div className="json-viewer">

                    <div className="json-header">

                        JSON Payload

                    </div>

                    <pre>

                        {
                            (() => {

                                try {

                                    return JSON.stringify(
                                        JSON.parse(data.rawPayload),
                                        null,
                                        4
                                    );

                                }
                                catch {

                                    return data.rawPayload;

                                }

                            })()
                        }

                    </pre>

                </div>

                <div className="custom-modal-footer">

                    <button
                        className="close-btn"
                        onClick={onClose}
                    >

                        Close

                    </button>

                </div>

            </div>

        </div>

    );

}

export default RequestModal;