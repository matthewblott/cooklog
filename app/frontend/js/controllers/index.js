import { application } from './application'

const modules = import.meta.glob('./**/*_controller.js', { eager: true })
import { Autocomplete } from 'stimulus-autocomplete'

application.register('autocomplete', Autocomplete)

for (const [path, module] of Object.entries(modules)) {
  const name = path
    .replace('./', '')
    .replace(/_controller\.js$/, '')
    .replaceAll('/', '--')
    .replaceAll('_', '-')

  application.register(name, module.default)
}
