import React from 'react'
import ReactDOM from 'react-dom/client'
import './style.css'
function App(){return <main className="shell"><header><span className="mark">W</span><b>WarrantyCare</b><small>Project setup</small></header><section><p className="eyebrow">AFTER-SALES SERVICE PORTAL</p><h1>Your product care,<br/><em>all in one place.</em></h1><p className="intro">The WarrantyCare workspace is ready for the next build step.</p><div className="steps"><div className="done"><b>01</b><span>Project foundation</span><i>Ready</i></div><div><b>02</b><span>Product registration</span><i>Next</i></div><div><b>03</b><span>Repair requests</span><i>Planned</i></div></div></section><footer>WarrantyCare · Customer · Technician · Manufacturer</footer></main>}
ReactDOM.createRoot(document.getElementById('root')).render(<React.StrictMode><App/></React.StrictMode>)
