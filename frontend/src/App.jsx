import { createContext, useContext, useEffect, useRef, useState } from 'react'
import { warrantyCareApi } from './services/api.js'

const serviceCentreId = '30000000-0000-4000-8000-000000000001'
const ToastContext = createContext(() => {})

export default function App() {
  const [toast, setToast] = useState(null)
  const [profileOpen, setProfileOpen] = useState(false)
  const profileMenuRef = useRef(null)
  const [session, setSession] = useState(() => {
    try { return JSON.parse(localStorage.getItem('warrantycare.account') || 'null') } catch { return null }
  })
  function notify(message, type = 'success') { setToast({ message, type, id: Date.now() + Math.random() }) }
  useEffect(() => {
    if (!toast) return undefined
    const timer = window.setTimeout(() => setToast(null), 4200)
    return () => window.clearTimeout(timer)
  }, [toast?.id])
  useEffect(() => {
    if (!profileOpen) return undefined
    function closeOnOutside(event) { if (!profileMenuRef.current?.contains(event.target)) setProfileOpen(false) }
    function closeOnEscape(event) { if (event.key === 'Escape') setProfileOpen(false) }
    document.addEventListener('mousedown', closeOnOutside)
    document.addEventListener('keydown', closeOnEscape)
    return () => { document.removeEventListener('mousedown', closeOnOutside); document.removeEventListener('keydown', closeOnEscape) }
  }, [profileOpen])
  function signIn(data) {
    localStorage.setItem('warrantycare.token', data.accessToken)
    localStorage.setItem('warrantycare.account', JSON.stringify(data.account))
    setSession(data.account)
  }
  function signOut() {
    setProfileOpen(false)
    localStorage.removeItem('warrantycare.token'); localStorage.removeItem('warrantycare.account'); setSession(null)
  }
  const roleName = session?.role === 'CUSTOMER' ? 'Customer portal' : session?.role === 'TECHNICIAN' ? 'Technician workspace' : 'Manufacturer admin'
  const roleLabel = session?.role === 'CUSTOMER' ? 'Customer' : session?.role === 'TECHNICIAN' ? 'Technician' : 'Manufacturer admin'
  return <ToastContext.Provider value={notify}>
    {!session ? <AuthPage onSignIn={signIn} /> : <div className="workspace">
      <aside className="sidebar"><div className="brand"><span className="brand-icon">W</span><b>WarrantyCare</b></div><p className="nav-label">{roleName.toUpperCase()}</p><a className="nav-item active">{session.role === 'CUSTOMER' ? 'My products & repairs' : session.role === 'TECHNICIAN' ? 'My job queue' : 'Operations overview'}</a></aside>
      <main className="content"><header className="page-header"><div><p className="eyebrow">{roleName.toUpperCase()}</p><h1>Hello, {session.displayName}</h1><p className="muted">{session.email}</p></div><div className="profile-menu" ref={profileMenuRef}><button type="button" className="avatar" aria-label="Open account menu" aria-controls="profile-menu" aria-expanded={profileOpen} onClick={() => setProfileOpen(open => !open)}>{session.displayName?.[0]?.toUpperCase()}</button>{profileOpen && <div className="profile-dropdown" id="profile-menu"><div className="profile-details"><b>{session.displayName}</b><span>{session.email}</span><small>{roleLabel}</small></div><button type="button" className="profile-logout" onClick={signOut}>Sign out</button></div>}</div></header>
        {session.role === 'CUSTOMER' && <CustomerPortal />}
        {session.role === 'TECHNICIAN' && <TechnicianWorkspace />}
        {session.role === 'MANUFACTURER_ADMIN' && <AdminWorkspace />}
      </main>
    </div>}
    {toast && <div className={`toast toast-${toast.type}`} role={toast.type === 'error' ? 'alert' : 'status'}><span className="toast-icon">{toast.type === 'error' ? '!' : '✓'}</span><span>{toast.message}</span><button className="toast-close" aria-label="Dismiss notification" onClick={() => setToast(null)}>×</button></div>}
  </ToastContext.Provider>
}

function AuthPage({ onSignIn }) {
  const notify = useContext(ToastContext)
  const [mode, setMode] = useState('login')
  const [form, setForm] = useState({ email: '', displayName: '', password: '' })
  const [busy, setBusy] = useState(false)
  const [showPassword, setShowPassword] = useState(false)
  async function submit(event) {
    event.preventDefault(); setBusy(true)
    try {
      if (mode === 'register') {
        await warrantyCareApi.registerCustomer(form)
        const data = await warrantyCareApi.login({ email: form.email, password: form.password })
        onSignIn(data)
      } else {
        const data = mode === 'bootstrap' ? await warrantyCareApi.bootstrapAdmin(form) : await warrantyCareApi.login(form)
        if (data?.accessToken) onSignIn(data)
        else notify('Admin setup is complete. Sign in with the account you just created.')
      }
    } catch (err) { notify(err.message, 'error') } finally { setBusy(false) }
  }
  const title = mode === 'register' ? 'Create your customer account' : mode === 'bootstrap' ? 'Create the first admin' : 'Sign in to WarrantyCare'
  return <main className="auth-shell"><section className="auth-card"><div className="brand auth-brand"><span className="brand-icon">W</span><b>WarrantyCare</b></div><p className="eyebrow">AFTER-SALES SERVICE PORTAL</p><h1>{title}</h1><p className="muted">Register products, request repairs, and follow each service update.</p>
    <form className="stack-form" onSubmit={submit}>
      {mode !== 'login' && <label>Your name<input required maxLength="160" value={form.displayName} onChange={e => setForm({ ...form, displayName: e.target.value })} /></label>}
      <label>Email<input required type="email" maxLength="320" value={form.email} onChange={e => setForm({ ...form, email: e.target.value })} /></label>
      <label>Password<span className="password-input-wrap"><input required type={showPassword ? 'text' : 'password'} minLength={mode === 'bootstrap' ? 12 : 8} maxLength="128" value={form.password} onChange={e => setForm({ ...form, password: e.target.value })} /><button type="button" className="password-visibility" aria-label={showPassword ? 'Hide password' : 'Show password'} aria-pressed={showPassword} onClick={() => setShowPassword(visible => !visible)}>{showPassword ? <svg viewBox="0 0 24 24" aria-hidden="true"><path d="M3 3l18 18M10.6 10.6a2 2 0 002.8 2.8"/><path d="M9.9 5.2A10.8 10.8 0 0112 5c5 0 8.5 4.2 9.5 6.2a1.8 1.8 0 010 1.6 12 12 0 01-3.1 3.7M6.2 6.2a13 13 0 00-3.7 5 1.8 1.8 0 000 1.6C3.5 14.8 7 19 12 19c1.4 0 2.7-.4 3.8-1"/></svg> : <svg viewBox="0 0 24 24" aria-hidden="true"><path d="M2.5 12s3.4-6.5 9.5-6.5 9.5 6.5 9.5 6.5-3.4 6.5-9.5 6.5S2.5 12 2.5 12z"/><circle cx="12" cy="12" r="2.5"/></svg>}</button></span></label>
      <button disabled={busy}>{busy ? 'Please wait…' : mode === 'register' ? 'Create account' : mode === 'bootstrap' ? 'Create admin' : 'Sign in'}</button>
    </form>
    <div className="auth-links">{mode === 'login' ? <><button className="link-button" onClick={() => setMode('register')}>Create customer account</button><button className="link-button" onClick={() => setMode('bootstrap')}>First-time admin setup</button></> : <button className="link-button" onClick={() => setMode('login')}>Back to sign in</button>}</div>
  </section></main>
}

function CustomerPortal() {
  const notify = useContext(ToastContext)
  const [models, setModels] = useState([]); const [policies, setPolicies] = useState([])
  const [products, setProducts] = useState([]); const [repairs, setRepairs] = useState([])
  const [history, setHistory] = useState({}); const [form, setForm] = useState({ productModelId: '', warrantyPolicyId: '', serialNumber: '', purchaseDate: '' })
  const [repairForm, setRepairForm] = useState({ registeredProductId: '', issueDescription: '', issueCategory: 'Power issue' })
  async function refresh() { const [p, r] = await Promise.all([warrantyCareApi.getMyProducts(), warrantyCareApi.getMyRepairs()]); setProducts(p || []); setRepairs(r || []) }
  useEffect(() => { Promise.all([warrantyCareApi.getProductModels(), warrantyCareApi.getMyProducts(), warrantyCareApi.getMyRepairs()]).then(([m,p,r]) => { setModels(m || []); setProducts(p || []); setRepairs(r || []) }).catch(e => notify(e.message, 'error')) }, [])
  async function changeModel(id) { setForm({ ...form, productModelId: id, warrantyPolicyId: '' }); try { setPolicies(id ? await warrantyCareApi.getPolicies(id) : []) } catch (err) { notify(err.message, 'error') } }
  async function registerProduct(e) { e.preventDefault(); try { await warrantyCareApi.registerProduct({ ...form, purchaseDate: form.purchaseDate }); notify('Product registered.'); setForm({ productModelId: '', warrantyPolicyId: '', serialNumber: '', purchaseDate: '' }); setPolicies([]); await refresh() } catch (err) { notify(err.message, 'error') } }
  async function raiseRepair(e) { e.preventDefault(); try { await warrantyCareApi.createRepair(repairForm); notify('Repair request submitted.'); setRepairForm({ ...repairForm, issueDescription: '' }); await refresh() } catch (err) { notify(err.message, 'error') } }
  async function loadHistory(id) { try { setHistory({ ...history, [id]: await warrantyCareApi.getRepairHistory(id) }); notify('Repair history loaded.') } catch (err) { notify(err.message, 'error') } }
  async function decide(id, accept) { try { await warrantyCareApi.respondToEstimate(id, accept); notify(accept ? 'Estimate accepted.' : 'Estimate declined.'); await refresh() } catch (err) { notify(err.message, 'error') } }
  return <>
    <section className="panel"><div className="panel-title"><div><h2>Register a product</h2><p className="muted">Add the serial number and purchase date to check warranty eligibility.</p></div></div>
      <form className="product-form" onSubmit={registerProduct}>
        <label>Product model<select required value={form.productModelId} onChange={e => changeModel(e.target.value)}><option value="">Select a product</option>{models.map(m => <option key={m.id} value={m.id}>{m.manufacturer} · {m.name} ({m.modelNumber})</option>)}</select></label>
        <label>Warranty policy<select required value={form.warrantyPolicyId} onChange={e => setForm({ ...form, warrantyPolicyId: e.target.value })} disabled={!policies.length}><option value="">Select a policy</option>{policies.map(p => <option key={p.id} value={p.id}>{p.name} · {p.durationInMonths} months</option>)}</select></label>
        <label>Serial number<input required maxLength="160" value={form.serialNumber} onChange={e => setForm({ ...form, serialNumber: e.target.value })} /></label>
        <label>Purchase date<input required type="date" max={new Date().toISOString().slice(0,10)} value={form.purchaseDate} onChange={e => setForm({ ...form, purchaseDate: e.target.value })} /></label>
        <div className="form-footer"><span className="muted">Warranty end date is calculated from the selected policy.</span><button>Register product</button></div>
      </form>
    </section>
    <section className="panel"><div className="panel-title"><div><h2>My products</h2><p className="muted">Warranty status for the products registered to your account.</p></div><span className="count">{products.length} products</span></div>
      {products.length === 0 ? <p className="muted">No products registered yet.</p> : products.map(p => <article className="product-row" key={p.id}><div className="product-icon">▣</div><div className="product-info"><b>{p.productName}</b><span>{p.manufacturer} · {p.modelNumber}</span><small>Serial {p.serialNumber}</small></div><div className="warranty"><span className={`badge ${p.isUnderWarranty ? 'valid' : 'expired'}`}>{p.isUnderWarranty ? 'Under warranty' : 'Out of warranty'}</span><small>Until {p.warrantyEndDate}</small></div></article>)}
    </section>
    <section className="panel"><div className="panel-title"><div><h2>Raise a repair request</h2><p className="muted">Select your registered product and describe the problem.</p></div></div>
      <form className="product-form" onSubmit={raiseRepair}><label>Registered product<select required value={repairForm.registeredProductId} onChange={e => setRepairForm({ ...repairForm, registeredProductId: e.target.value })}><option value="">Select a product</option>{products.map(p => <option key={p.id} value={p.id}>{p.productName} · {p.serialNumber}</option>)}</select></label>
        <label>Issue category<select value={repairForm.issueCategory} onChange={e => setRepairForm({ ...repairForm, issueCategory: e.target.value })}>{['Power issue','Display issue','Cooling / heating','Noise','Physical damage','Other'].map(x => <option key={x}>{x}</option>)}</select></label>
        <label className="wide">Describe the issue<textarea required maxLength="2000" rows="3" value={repairForm.issueDescription} onChange={e => setRepairForm({ ...repairForm, issueDescription: e.target.value })} /></label><div className="form-footer"><span className="muted">A repair reference will appear in your repair history.</span><button disabled={!products.length}>Submit request</button></div>
      </form>
    </section>
    <section className="panel"><div className="panel-title"><div><h2>My repairs</h2><p className="muted">Follow status changes and respond to estimates here.</p></div><button className="secondary" onClick={() => refresh().catch(e => notify(e.message, 'error'))}>Refresh</button></div>
      {repairs.length === 0 ? <p className="muted">No repair requests yet.</p> : repairs.map(r => <article className="case-card" key={r.id}><div className="case-head"><div><b>{r.productName}</b><p className="muted">{r.issueCategory} · {new Date(r.createdAt).toLocaleDateString()}</p></div><span className="badge valid">{r.status.replaceAll('_',' ')}</span></div><p>{r.issueDescription}</p>
        {r.estimateId && <div className="estimate-box"><span>Estimate: {r.estimateCurrency} {Number(r.estimateLabourAmount).toFixed(2)} labour · {r.estimateDecision}</span>{r.estimateDecision === 'PENDING' && <div className="button-row"><button onClick={() => decide(r.id,true)}>Accept estimate</button><button className="secondary" onClick={() => decide(r.id,false)}>Decline</button></div>}</div>}
        {r.serviceReportSummary && <div className="report-box"><b>Service report</b><p>{r.serviceReportSummary}</p><small>Completed {r.completedAt ? new Date(r.completedAt).toLocaleString() : ''}</small></div>}
        <button className="link-button" onClick={() => loadHistory(r.id)}>View status history</button>{history[r.id] && <ol className="history-list">{history[r.id].map(h => <li key={h.id}><b>{h.nextStatus.replaceAll('_',' ')}</b><span>{h.note} · {new Date(h.changedAt).toLocaleString()}</span></li>)}</ol>}
      </article>)}
    </section>
  </>
}

function AdminWorkspace() {
  const notify = useContext(ToastContext)
  const [dashboard, setDashboard] = useState(null); const [technicians, setTechnicians] = useState([]); const [centres, setCentres] = useState([])
  const [assignmentSelections, setAssignmentSelections] = useState({}); const [assigningId, setAssigningId] = useState('')
  const assignmentInProgress = useRef(new Set())
  const [centreForm, setCentreForm] = useState({ name: '', address: '' })
  const [models, setModels] = useState([]); const [catalogForm, setCatalogForm] = useState({ name: '', manufacturer: '', modelNumber: '' })
  const [policyForm, setPolicyForm] = useState({ productModelId: '', name: 'Standard Warranty', durationInMonths: '12' })
  const [form, setForm] = useState({ serviceCentreId, email: '', displayName: '', password: '' })
  async function refresh() { const [d,t,m,c] = await Promise.all([warrantyCareApi.getAdminDashboard(),warrantyCareApi.getTechnicians(),warrantyCareApi.getProductModels(),warrantyCareApi.getServiceCentres()]); setDashboard(d); setTechnicians(t || []); setModels(m || []); setCentres(c || []) }
  useEffect(() => { refresh().catch(e => notify(e.message, 'error')) }, [])
  async function createTech(e) { e.preventDefault(); try { await warrantyCareApi.registerTechnician(form); notify('Technician account created.'); setForm({ ...form, email: '', displayName: '', password: '' }); await refresh() } catch (err) { notify(err.message, 'error') } }
  // Reload centres after saving so the updated list appears in dropdowns immediately.
  async function addCentre(e) { e.preventDefault(); try { await warrantyCareApi.createServiceCentre(centreForm); notify('Service centre created.'); setCentreForm({ name: '', address: '' }); await refresh() } catch (err) { notify(err.message, 'error') } }
  async function assign(repairId) { const technicianId = assignmentSelections[repairId]; if (!technicianId || assignmentInProgress.current.has(repairId)) return; assignmentInProgress.current.add(repairId); setAssigningId(repairId); try { await warrantyCareApi.assignRepair(repairId, technicianId); notify('Technician assigned to the repair.'); setAssignmentSelections(current => ({ ...current, [repairId]: '' })); await refresh() } catch (err) { notify(err.message, 'error') } finally { assignmentInProgress.current.delete(repairId); setAssigningId('') } }
  async function addModel(e) { e.preventDefault(); try { await warrantyCareApi.createProductModel(catalogForm); notify('Product model created.'); setCatalogForm({ name: '', manufacturer: '', modelNumber: '' }); await refresh() } catch (err) { notify(err.message, 'error') } }
  async function addPolicy(e) { e.preventDefault(); try { await warrantyCareApi.createWarrantyPolicy({ ...policyForm, durationInMonths: Number(policyForm.durationInMonths) }); notify('Warranty policy created.'); setPolicyForm({ ...policyForm, name: 'Standard Warranty', durationInMonths: '12' }); await refresh() } catch (err) { notify(err.message, 'error') } }
  return <>
    <section className="metric-grid">{[['Open requests',dashboard?.openRequests],['Assigned jobs',dashboard?.assignedJobs],['Overdue jobs',dashboard?.overdueJobs],['Completed',dashboard?.completedJobs],['Avg. turnaround',dashboard ? `${dashboard.averageRepairDays} days` : '—']].map(([label,value]) => <article className="metric-card" key={label}><span>{label}</span><b>{value ?? '—'}</b></article>)}</section>
    <div className="analytics-grid"><section className="panel"><h2>Common defect categories</h2>{dashboard?.commonIssues?.length ? dashboard.commonIssues.map(x => <div className="staff-row" key={x.name}><b>{x.name}</b><span>{x.count} repairs</span></div>) : <p className="muted">No repair data yet.</p>}</section><section className="panel"><h2>Most repaired product models</h2>{dashboard?.mostRepairedModels?.length ? dashboard.mostRepairedModels.map(x => <div className="staff-row" key={x.name}><b>{x.name}</b><span>{x.count} repairs</span></div>) : <p className="muted">No repair data yet.</p>}</section></div>
    <section className="panel"><div className="panel-title"><div><h2>Repair requests</h2><p className="muted">Review new requests and assign them to a technician.</p></div><button className="secondary" onClick={() => refresh().catch(e => notify(e.message, 'error'))}>Refresh</button></div>{dashboard?.recentRequests?.length ? dashboard.recentRequests.map(r => { const selectedTechnicianId = assignmentSelections[r.id] || ''; const alreadyAssigned = r.status === 'ASSIGNED' && selectedTechnicianId === r.assignedTechnicianId; const canAssign = r.status === 'SUBMITTED' || r.status === 'ASSIGNED'; return <article className="case-card" key={r.id}><div className="case-head"><div><b>{r.productName}</b><p className="muted">{r.issueCategory} · {new Date(r.createdAt).toLocaleDateString()}</p></div><span className="badge valid">{r.status.replaceAll('_',' ')}</span></div><p>{r.issueDescription}</p><div className="assignment-controls"><select disabled={!canAssign || assigningId === r.id} value={selectedTechnicianId} onChange={e => setAssignmentSelections(current => ({ ...current, [r.id]: e.target.value }))}><option value="">Select a technician</option>{technicians.map(t => <option key={t.id} value={t.id}>{t.displayName} · {t.email}</option>)}</select><button className="assign-button" disabled={!selectedTechnicianId || assigningId === r.id || !canAssign || alreadyAssigned} onClick={() => assign(r.id)}>{assigningId === r.id ? 'Assigning…' : alreadyAssigned ? 'Already assigned' : r.assignedTechnicianId ? 'Reassign technician' : 'Assign technician'}</button></div></article>}) : <p className="muted">No repair requests yet.</p>}</section>
    <section className="panel"><div className="panel-title"><div><h2>Technicians</h2><p className="muted">Create accounts for service-centre technicians.</p></div><span className="count">{technicians.length} active</span></div>
      {technicians.map(t => <div className="staff-row" key={t.id}><b>{t.displayName}</b><span>{t.email}</span></div>)}
      <form className="product-form staff-form" onSubmit={createTech}><label>Name<input required maxLength="160" value={form.displayName} onChange={e => setForm({ ...form, displayName: e.target.value })} /></label><label>Email<input required type="email" value={form.email} onChange={e => setForm({ ...form, email: e.target.value })} /></label><label>Temporary password<input required type="password" minLength="8" value={form.password} onChange={e => setForm({ ...form, password: e.target.value })} /></label><label>Service centre<select required value={form.serviceCentreId} onChange={e => setForm({ ...form, serviceCentreId: e.target.value })}><option value="">Select service centre</option>{centres.map(c => <option value={c.id} key={c.id}>{c.name}</option>)}</select></label><div className="form-footer"><span className="muted">Give the technician their account email and temporary password.</span><button disabled={!centres.length}>Create technician</button></div></form>
    </section>
    <section className="panel"><div className="panel-title"><div><h2>Service centres</h2><p className="muted">Technicians are assigned to one active service centre.</p></div><span className="count">{centres.length} active</span></div>{centres.map(c => <div className="staff-row" key={c.id}><b>{c.name}</b><span>{c.address}</span></div>)}<form className="product-form staff-form" onSubmit={addCentre}><label>Service centre name<input required maxLength="160" value={centreForm.name} onChange={e => setCentreForm({ ...centreForm, name: e.target.value })} /></label><label>Address<input required maxLength="1000" value={centreForm.address} onChange={e => setCentreForm({ ...centreForm, address: e.target.value })} /></label><div className="form-footer"><span className="muted">Add authorised service locations.</span><button>Create service centre</button></div></form></section>
    <section className="panel"><div className="panel-title"><div><h2>Product catalogue & warranty policies</h2><p className="muted">Add supported models and the warranty duration used to check coverage.</p></div><span className="count">{models.length} models</span></div>
      <form className="product-form" onSubmit={addModel}><label>Product name<input required maxLength="160" value={catalogForm.name} onChange={e => setCatalogForm({ ...catalogForm, name: e.target.value })} /></label><label>Manufacturer<input required maxLength="160" value={catalogForm.manufacturer} onChange={e => setCatalogForm({ ...catalogForm, manufacturer: e.target.value })} /></label><label>Model number<input required maxLength="100" value={catalogForm.modelNumber} onChange={e => setCatalogForm({ ...catalogForm, modelNumber: e.target.value })} /></label><div className="form-footer"><span className="muted">Model numbers must be unique.</span><button>Add product model</button></div></form>
      <form className="product-form staff-form" onSubmit={addPolicy}><label>Product model<select required value={policyForm.productModelId} onChange={e => setPolicyForm({ ...policyForm, productModelId: e.target.value })}><option value="">Select model</option>{models.map(m => <option key={m.id} value={m.id}>{m.name} · {m.modelNumber}</option>)}</select></label><label>Policy name<input required maxLength="160" value={policyForm.name} onChange={e => setPolicyForm({ ...policyForm, name: e.target.value })} /></label><label>Duration in months<input type="number" min="1" max="120" required value={policyForm.durationInMonths} onChange={e => setPolicyForm({ ...policyForm, durationInMonths: e.target.value })} /></label><div className="form-footer"><span className="muted">Warranty is calculated from purchase date and policy duration.</span><button disabled={!models.length}>Add warranty policy</button></div></form>
    </section>
  </>
}

function TechnicianWorkspace() {
  const notify = useContext(ToastContext)
  const [jobs, setJobs] = useState([]); const [selected, setSelected] = useState('')
  const [repairSuggestions, setRepairSuggestions] = useState({}); const [suggestionErrors, setSuggestionErrors] = useState({}); const [generatingRepairId, setGeneratingRepairId] = useState('')
  const suggestionRequestsInProgress = useRef(new Set())
  const [diagnosis, setDiagnosis] = useState({ fault: '', findings: '', recommendedAction: '' }); const [estimate, setEstimate] = useState({ labourAmount: '0', currency: 'USD', description: 'Replacement part', quantity: '1', unitPrice: '0' }); const [summary, setSummary] = useState(''); const [part, setPart] = useState({ partName: '', quantity: '1', unitCost: '0' })
  async function refresh() { const data = await warrantyCareApi.getJobQueue(); setJobs(data || []) }
  useEffect(() => { refresh().catch(e => notify(e.message, 'error')) }, [])
  const job = jobs.find(x => x.id === selected)
  async function act(action, success) { try { await action(); notify(success); await refresh() } catch (err) { notify(err.message, 'error') } }
  async function generateSuggestions(repairId) {
    if (suggestionRequestsInProgress.current.size > 0) return
    suggestionRequestsInProgress.current.add(repairId)
    setGeneratingRepairId(repairId)
    setSuggestionErrors(current => ({ ...current, [repairId]: '' }))
    try {
      const result = await warrantyCareApi.generateRepairSuggestions(repairId)
      setRepairSuggestions(current => ({ ...current, [repairId]: result }))
    } catch (err) {
      setSuggestionErrors(current => ({ ...current, [repairId]: err.message }))
    } finally {
      suggestionRequestsInProgress.current.delete(repairId)
      setGeneratingRepairId(current => current === repairId ? '' : current)
    }
  }
  return <>
    <section className="panel"><div className="panel-title"><div><h2>Assigned job queue</h2><p className="muted">Choose a job to record the diagnosis and service result.</p></div><div className="button-row"><span className="count">{jobs.length} jobs</span><button className="secondary" onClick={() => refresh().catch(e => notify(e.message, 'error'))}>Refresh queue</button></div></div>
      {jobs.length === 0 ? <p className="muted">No jobs assigned to you yet.</p> : <div className="job-grid">{jobs.map(j => <button className={`job-card ${selected === j.id ? 'selected' : ''}`} key={j.id} onClick={() => setSelected(j.id)}><b>{j.productName}</b><span>{j.issueCategory} · {j.status.replaceAll('_',' ')}</span><small>{j.issueDescription}</small></button>)}</div>}
    </section>
    {job && <><section className="panel copilot-panel"><div className="copilot-controls"><p className="copilot-warning" role="note"><strong>Note:</strong> AI suggestions may be inaccurate. Verify them and follow manufacturer safety procedures.</p><button type="button" disabled={Boolean(generatingRepairId)} onClick={() => generateSuggestions(job.id)}>{generatingRepairId === job.id ? 'Generating suggestion…' : 'Generate report suggestion'}</button></div>
      {suggestionErrors[job.id] && <div className="alert error" role="alert">{suggestionErrors[job.id]}</div>}
      {repairSuggestions[job.id] && <div className="copilot-result" aria-live="polite"><div className="copilot-summary"><span>Issue summary</span><p>{repairSuggestions[job.id].issueSummary}</p></div><div className="copilot-columns"><div><h3>Possible causes</h3>{repairSuggestions[job.id].possibleCauses?.length ? <ul>{repairSuggestions[job.id].possibleCauses.map((x, i) => <li key={i}>{x}</li>)}</ul> : <p className="muted">No likely causes identified.</p>}</div><div><h3>Suggested diagnostic checks</h3>{repairSuggestions[job.id].suggestedDiagnosticChecks?.length ? <ul>{repairSuggestions[job.id].suggestedDiagnosticChecks.map((x, i) => <li key={i}>{x}</li>)}</ul> : <p className="muted">No diagnostic checks generated.</p>}</div></div><p className="copilot-disclaimer">Suggestions are for review only. They do not change or save the work order.</p></div>}
    </section>{job.status === 'ASSIGNED' ? <section className="panel"><div className="panel-title"><div><h2>Diagnosis</h2><p className="muted">Record the fault, findings and recommended action.</p></div></div><form className="product-form" onSubmit={e => { e.preventDefault(); act(() => warrantyCareApi.saveDiagnosis(job.id, diagnosis), 'Diagnosis recorded.') }}><label>Fault<input required value={diagnosis.fault} onChange={e => setDiagnosis({ ...diagnosis, fault: e.target.value })} /></label><label>Recommended action<input required value={diagnosis.recommendedAction} onChange={e => setDiagnosis({ ...diagnosis, recommendedAction: e.target.value })} /></label><label className="wide">Findings<textarea rows="3" required value={diagnosis.findings} onChange={e => setDiagnosis({ ...diagnosis, findings: e.target.value })} /></label><div className="form-footer"><span className="muted">For out-of-warranty products, submit an estimate for customer approval.</span><button>Save diagnosis</button></div></form></section> : <section className="panel"><h2>Diagnosis step complete</h2><p className="muted">This job is {job.status.replaceAll('_', ' ').toLowerCase()}. Its diagnosis can’t be submitted again.</p></section>}
      {job.status === 'DIAGNOSED' && <section className="panel"><div className="panel-title"><div><h2>Repair action</h2><p className="muted">Start an in-warranty repair or submit an estimate for an out-of-warranty repair.</p></div></div><div className="button-row"><button className="secondary" onClick={() => act(() => warrantyCareApi.startRepair(job.id), 'Repair started.')}>Start in-warranty repair</button></div><form className="product-form estimate-form" onSubmit={e => { e.preventDefault(); act(() => warrantyCareApi.submitEstimate(job.id, { labourAmount: Number(estimate.labourAmount), currency: estimate.currency, items: [{ description: estimate.description, quantity: Number(estimate.quantity), unitPrice: Number(estimate.unitPrice) }] }), 'Estimate sent to customer.') }}><label>Labour amount<input type="number" min="0" step="0.01" required value={estimate.labourAmount} onChange={e => setEstimate({ ...estimate, labourAmount: e.target.value })} /></label><label>Currency<input maxLength="3" required value={estimate.currency} onChange={e => setEstimate({ ...estimate, currency: e.target.value.toUpperCase() })} /></label><label>Part / service item<input required value={estimate.description} onChange={e => setEstimate({ ...estimate, description: e.target.value })} /></label><label>Quantity<input type="number" min="0.01" step="0.01" required value={estimate.quantity} onChange={e => setEstimate({ ...estimate, quantity: e.target.value })} /></label><label>Unit price<input type="number" min="0" step="0.01" required value={estimate.unitPrice} onChange={e => setEstimate({ ...estimate, unitPrice: e.target.value })} /></label><div className="form-footer"><span className="muted">The database validates warranty and estimate rules.</span><button>Submit estimate</button></div></form></section>}
      {job.status === 'IN_REPAIR' && <><section className="panel"><div className="panel-title"><div><h2>Parts used</h2><p className="muted">Record parts consumed during this repair.</p></div></div><form className="product-form" onSubmit={e => { e.preventDefault(); act(() => warrantyCareApi.recordPartUsed(job.id, { ...part, quantity: Number(part.quantity), unitCost: Number(part.unitCost) }), 'Part use recorded.') }}><label>Part name<input required maxLength="200" value={part.partName} onChange={e => setPart({ ...part, partName: e.target.value })} /></label><label>Quantity<input type="number" min="0.01" step="0.01" required value={part.quantity} onChange={e => setPart({ ...part, quantity: e.target.value })} /></label><label>Unit cost<input type="number" min="0" step="0.01" required value={part.unitCost} onChange={e => setPart({ ...part, unitCost: e.target.value })} /></label><div className="form-footer"><span className="muted">Parts are stored on this repair record.</span><button className="secondary">Record part</button></div></form></section><section className="panel"><div className="panel-title"><div><h2>Complete repair</h2><p className="muted">Add the service summary before closing the job.</p></div></div><form className="product-form" onSubmit={e => { e.preventDefault(); act(() => warrantyCareApi.completeRepair(job.id, { summary }), 'Repair completed.') }}><label className="wide">Completion summary<textarea required maxLength="4000" rows="4" value={summary} onChange={e => setSummary(e.target.value)} /></label><div className="form-footer"><span className="muted">Completion is recorded in the customer’s repair history.</span><button>Mark completed</button></div></form></section></>}
    </>}
  </>
}
