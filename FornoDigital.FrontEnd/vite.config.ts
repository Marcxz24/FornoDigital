import react from '@vitejs/plugin-react'
import { defineConfig, loadEnv } from 'vite'

// https://vite.dev/config/
export default defineConfig(({ mode }) => {
  const env = loadEnv(mode, process.cwd(), '')

  // Endereço da API usado pelo proxy de desenvolvimento.
  const apiProxyTarget = env.VITE_API_PROXY_TARGET?.trim() || 'https://localhost:7199'

  return {
    plugins: [react()],
    server: {
      // O navegador chama /api na mesma origem do frontend e o Vite repassa para a API.
      // Assim o cookie de sessão (HttpOnly, SameSite=Strict) é tratado como do próprio site.
      proxy: {
        '/api': {
          target: apiProxyTarget,
          changeOrigin: true,
          // Aceita o certificado de desenvolvimento do ASP.NET Core (dotnet dev-certs).
          secure: false,
        },
      },
    },
  }
})
