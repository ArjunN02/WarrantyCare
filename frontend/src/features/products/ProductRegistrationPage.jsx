import { useEffect, useState } from 'react'
import { warrantyCareApi } from '../../services/api.js'

export default function ProductRegistrationPage() {
  const [models, setModels] = useState([])
  const [policies, setPolicies] = useState([])
  const [products, setProducts] = useState([])
  const [form, setForm] = useState({ productModelId: '', warrantyPolicyId: '', serialNumber: '', purchaseDate: '' })
  const [error, setError] = useState('')
  const [notice, setNotice] = useState('')
  const [loading, setLoading] = useState(true)

  useEffect(() => {
    warrantyCareApi.getProductModels()
      .then((modelRows) => setModels(modelRows))
      .catch((err) => setError(err.message))
      .finally(() => setLoading(false))
  }, [])

  async function onModelChange(productModelId) {
    setForm((current) => ({ ...current, productModelId, warrantyPolicyId: '' }))
    if (!productModelId) { setPolicies([]); return }
    try { setPolicies(await warrantyCareApi.getPolicies(productModelId)) }
    catch (err) { setError(err.message) }
  }

  async function handleSubmit(event) {
    event.preventDefault()
    setError(''); setNotice('')
    try {
      await warrantyCareApi.registerProduct({ ...form })
      setNotice('Product registered successfully.')
      setForm({ productModelId: '', warrantyPolicyId: '', serialNumber: '', purchaseDate: '' })
      setPolicies([])
      setProducts(await warrantyCareApi.getMyProducts())
    } catch (err) { setError(err.message) }
  }

  return <div className="workspace">
    <aside className="sidebar"><div className="brand"><span className="brand-icon">W</span><b>WarrantyCare</b></div><p className="nav-label">CUSTOMER PORTAL</p><a className="nav-item active">My products</a><a className="nav-item">Repair requests</a></aside>
    <main className="content"><header className="page-header"><div><p className="eyebrow">CUSTOMER PORTAL</p><h1>My products</h1><p className="muted">Register a product and check its warranty at a glance.</p></div><div className="avatar">C</div></header>
      <section className="panel"><div className="panel-title"><div><h2>Register a product</h2><p className="muted">Use the details shown on your product and purchase proof.</p></div></div>
        {error && <div className="alert error" role="alert">{error}</div>}{notice && <div className="alert success" role="status">{notice}</div>}
        <form className="product-form" onSubmit={handleSubmit}>
          <label>Product model<select required value={form.productModelId} onChange={(e) => onModelChange(e.target.value)}><option value="">Select a product</option>{models.map((m) => <option key={m.id} value={m.id}>{m.manufacturer} · {m.name} ({m.modelNumber})</option>)}</select></label>
          <label>Warranty policy<select required value={form.warrantyPolicyId} onChange={(e) => setForm({ ...form, warrantyPolicyId: e.target.value })} disabled={!policies.length}><option value="">Select a policy</option>{policies.map((p) => <option key={p.id} value={p.id}>{p.name} · {p.durationInMonths} months</option>)}</select></label>
          <label>Serial number<input required maxLength="160" value={form.serialNumber} onChange={(e) => setForm({ ...form, serialNumber: e.target.value })} placeholder="Enter the serial number" /></label>
          <label>Purchase date<input required type="date" max={new Date().toISOString().slice(0, 10)} value={form.purchaseDate} onChange={(e) => setForm({ ...form, purchaseDate: e.target.value })} /></label>
          <div className="form-footer"><span className="muted">Customer sign-in and secure registration are the next step.</span><button disabled>Register product</button></div>
        </form>
      </section>
      <section className="panel products-panel"><div className="panel-title"><div><h2>Registered products</h2><p className="muted">Your products and current warranty status.</p></div><span className="count">{products.length} products</span></div>
        {loading ? <p className="muted">Loading your products…</p> : products.length === 0 ? <div className="empty"><div className="empty-icon">▣</div><b>No products registered yet</b><p className="muted">Products you register will appear here.</p></div> : <div className="product-list">{products.map((p) => <article className="product-row" key={p.id}><div className="product-icon">▣</div><div className="product-info"><b>{p.productName}</b><span>{p.manufacturer} · {p.modelNumber}</span><small>Serial {p.serialNumber}</small></div><div className="warranty"><span className={p.isUnderWarranty ? 'badge valid' : 'badge expired'}>{p.isUnderWarranty ? 'Under warranty' : 'Out of warranty'}</span><small>Until {p.warrantyEndDate}</small></div></article>)}</div>}
      </section>
    </main>
  </div>
}


