import { defineConfig } from 'vite'

export default defineConfig({
  publicDir: false,
  build: {
    outDir: 'wwwroot/js',
    emptyOutDir: true,
    sourcemap: true,
    modulePreload: false,
    rollupOptions: {
      input: 'frontend/js/application.js',
      output: {
        entryFileNames: 'application.js',
        inlineDynamicImports: true
      }
    }
  }
})
