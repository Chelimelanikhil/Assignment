import { useEffect, useState } from "react";
import { FaTimes, FaPaperPlane } from "react-icons/fa";

function JsonEditorModal({

    title,

    open,

    onClose,

    onSubmit

}) {

    const [json, setJson] = useState("{}");
    const [error, setError] = useState("");

    useEffect(() => {

        if (open) {

            setJson("{}");
            setError("");

        }

    }, [open]);

    if (!open)
        return null;

    const handleClose = () => {

        setJson("{}");
        setError("");

        onClose();

    };

    const send = async () => {

        try {

            setError("");

            const payload = JSON.parse(json);

            await onSubmit(payload);

            handleClose();

        }
        catch (ex) {

            setError(ex.message);

        }

    };

    return (

        <div className="custom-modal-overlay">

            <div className="editor-modal">

                <div className="editor-header">

                    <h3>

                        {title}

                    </h3>

                    <button
                        className="close-modal-btn"
                        onClick={handleClose}
                    >

                        <FaTimes />

                    </button>

                </div>

                <div className="editor-body">

                    <textarea

                        className="json-editor"

                        value={json}

                        placeholder={`{
    "property1": "",
    "property2": ""
}`}

                        onChange={(e) =>

                            setJson(e.target.value)

                        }

                    />

                    {

                        error &&

                        <div className="json-error">

                            {error}

                        </div>

                    }

                </div>

                <div className="editor-footer">

                    <button
                        className="btn btn-outline-secondary"
                        onClick={handleClose}
                    >

                        Cancel

                    </button>

                    <button
                        className="btn btn-primary"
                        onClick={send}
                        disabled={!json.trim()}
                    >

                        <FaPaperPlane className="me-2" />

                        Send Request

                    </button>

                </div>

            </div>

        </div>

    );

}

export default JsonEditorModal;