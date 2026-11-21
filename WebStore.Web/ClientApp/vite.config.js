import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'
import { rootCertificates } from 'node:tls'
import { Agent } from 'node:https'
import { readFileSync } from 'node:fs'

// Dodatkowy certyfikat deweloperski nie wyłącza walidacji TLS dla proxy.
const caFile = process.env.WEBSTORE_DEV_CA_FILE
const agent = new Agent({ ca: caFile ? [...rootCertificates, readFileSync(caFile, 'utf8')] : rootCertificates })
const proxy = { target: 'https://localhost:7080', secure: true, agent }

export default defineConfig({
  plugins: [react()],
  server: { proxy: { '/api': proxy, '/swagger': proxy } },
  build: { outDir: '../wwwroot', emptyOutDir: true },
})
