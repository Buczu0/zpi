import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'
import { rootCertificates } from 'node:tls'
import { Agent } from 'node:https'
import { readFileSync } from 'node:fs'

// Dodatkowy certyfikat deweloperski nie wyłącza walidacji TLS dla proxy.
const caFile = process.env.WEBSTORE_DEV_CA_FILE
const ca = caFile ? [...rootCertificates, readFileSync(caFile, 'utf8')] : rootCertificates
const target = new URL(process.env.WEBSTORE_DEV_BACKEND_URL ?? 'https://localhost:7080')
if (target.protocol !== 'https:') throw new Error('Proxy WebStore wymaga adresu HTTPS.')
const agent = new Agent({ ca })
const proxy = { target: target.origin, secure: true, agent, ca }

export default defineConfig({
  plugins: [react()],
  server: { proxy: { '/api': proxy, '/swagger': proxy, '/chatHub': { ...proxy, ws: true } } },
  build: { outDir: '../wwwroot', emptyOutDir: true },
})
