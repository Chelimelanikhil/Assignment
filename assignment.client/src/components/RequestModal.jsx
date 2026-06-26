function RequestModal({ data, onClose }) {

    if (!data)
        return null;

    return (

        <div
            className="modal fade show"
            style={{
                display: "block",
                background: "rgba(0,0,0,.5)"
            }}
        >

            <div className="modal-dialog modal-lg">

                <div className="modal-content">

                    <div className="modal-header">

                        <h5>

                            Raw Request

                        </h5>

                        <button
                            className="btn-close"
                            onClick={onClose}
                        />

                    </div>

                    <div className="modal-body">

                        <p>

                            <b>Reference ID : </b>

                            {data.referenceId}

                        </p>

                        <p>

                            <b>Domain : </b>

                            {data.domain}

                        </p>

                        <pre
                            style={{
                                background: "#f8f9fa",
                                padding: 15,
                                borderRadius: 8,
                                maxHeight: 400,
                                overflow: "auto"
                            }}
                        >

                            {
                                JSON.stringify(
                                    data.rawPayload,
                                    null,
                                    4
                                )
                            }

                        </pre>

                    </div>

                    <div className="modal-footer">

                        <button
                            className="btn btn-secondary"
                            onClick={onClose}
                        >

                            Close

                        </button>

                    </div>

                </div>

            </div>

        </div>

    );

}

export default RequestModal;