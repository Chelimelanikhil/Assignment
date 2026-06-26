import axios from "axios";

const api = axios.create({
    baseURL: "/api"
});

export const getSummary = () => api.get("/dashboard/summary");

export const getCustomerLogs = () => api.get("/dashboard/customers");

export const getItemLogs = () => api.get("/dashboard/items");

export const getLogDetails = (id) =>
    api.get(`/dashboard/details/${id}`);

export const postCustomer = (payload) =>
    api.post("/customers/ingest", payload);

export const postItem = (payload) =>
    api.post("/items/ingest", payload);