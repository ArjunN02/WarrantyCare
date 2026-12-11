const apiBaseUrl = import.meta.env.VITE_API_BASE_URL || 'http://localhost:5068/api'

async function request(path, options = {}) {
  const token = localStorage.getItem('warrantycare.token')
  let response
  try {
    response = await fetch(`${apiBaseUrl}${path}`, {
      ...options,
      headers: { 'Content-Type': 'application/json', ...(token ? { Authorization: `Bearer ${token}` } : {}), ...options.headers },
    })
  } catch (error) {
    if (error?.name === 'TimeoutError' || error?.name === 'AbortError')
      throw new Error('Repair suggestions timed out. Check that the backend and Ollama are running, then try again.')
    throw error
  }
  if (!response.ok) {
    const body = await response.json().catch(() => null)
    throw new Error(body?.message || `Request failed (${response.status})`)
  }
  if (response.status === 204) return null
  const body = await response.json()
  return body?.data ?? body
}

export const warrantyCareApi = {
  registerCustomer: (payload) => request('/auth/registerCustomer', { method: 'POST', body: JSON.stringify(payload) }),
  bootstrapAdmin: (payload) => request('/auth/bootstrapAdmin', { method: 'POST', body: JSON.stringify(payload) }),
  login: (payload) => request('/auth/login', { method: 'POST', body: JSON.stringify(payload) }),
  getProductModels: () => request('/products/getProductModels'),
  getPolicies: (productModelId) => request(`/products/getWarrantyPolicies/${productModelId}`),
  getMyProducts: () => request('/customer/products/getMyProducts'),
  registerProduct: (payload) => request('/customer/products/registerProduct', { method: 'POST', body: JSON.stringify(payload) }),
  createRepair: (payload) => request('/customer/repairs/createRepairRequest', { method: 'POST', body: JSON.stringify(payload) }),
  getMyRepairs: () => request('/customer/repairs/getMyRepairs'),
  respondToEstimate: (id, accept) => request(`/customer/repairs/respondToEstimate/${id}?accept=${accept}`, { method: 'POST' }),
  getRepairHistory: (id) => request(`/customer/repairs/getRepairHistory/${id}`),
  getAdminDashboard: () => request('/admin/getDashboard'),
  getTechnicians: () => request('/admin/getTechnicians'),
  getServiceCentres: () => request('/admin/getServiceCentres'),
  createServiceCentre: (payload) => request('/admin/createServiceCentre', { method: 'POST', body: JSON.stringify(payload) }),
  registerTechnician: (payload) => request('/admin/registerTechnician', { method: 'POST', body: JSON.stringify(payload) }),
  createProductModel: (payload) => request('/admin/catalog/createProductModel', { method: 'POST', body: JSON.stringify(payload) }),
  createWarrantyPolicy: (payload) => request('/admin/catalog/createWarrantyPolicy', { method: 'POST', body: JSON.stringify(payload) }),
  assignRepair: (repairId, technicianId) => request(`/admin/assignRepair/${repairId}?technicianId=${technicianId}`, { method: 'POST' }),
  getJobQueue: () => request('/technician/getJobQueue'),
  generateRepairSuggestions: (id) => request(`/technician/generateRepairSuggestions/${id}`, { method: 'POST', signal: AbortSignal.timeout(120_000) }),
  saveDiagnosis: (id, payload) => request(`/technician/saveDiagnosis/${id}`, { method: 'POST', body: JSON.stringify(payload) }),
  submitEstimate: (id, payload) => request(`/technician/submitEstimate/${id}`, { method: 'POST', body: JSON.stringify(payload) }),
  startRepair: (id) => request(`/technician/startRepair/${id}`, { method: 'POST' }),
  completeRepair: (id, payload) => request(`/technician/completeRepair/${id}`, { method: 'POST', body: JSON.stringify(payload) }),
  recordPartUsed: (id, payload) => request(`/technician/recordPartUsed/${id}`, { method: 'POST', body: JSON.stringify(payload) }),
}


