const apiBaseUrl = import.meta.env.VITE_API_BASE_URL || 'http://localhost:5000/api'

async function request(path, options = {}) {
  const response = await fetch(`${apiBaseUrl}${path}`, {
    ...options,
    headers: { 'Content-Type': 'application/json', ...options.headers },
  })
  if (!response.ok) {
    const message = await response.text()
    throw new Error(message || `Request failed (${response.status})`)
  }
  if (response.status === 204) return null
  return response.json()
}

export const warrantyCareApi = {
  getProductModels: () => request('/products/getProductModels'),
  getPolicies: (productModelId) => request(`/products/getWarrantyPolicies/${productModelId}`),
  getMyProducts: () => request('/customer/products'),
  registerProduct: (payload) => request('/customer/products', { method: 'POST', body: JSON.stringify(payload) }),
}


