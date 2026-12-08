import Icon from './Icon'

export function Brand({ dark = false }: { dark?: boolean }) {
  return (
    <div className="flex items-center gap-3">
      <span
        className={`grid size-10 shrink-0 place-items-center rounded-lg ${
          dark ? 'bg-[#173d2a] text-white' : 'bg-[#dcebdd] text-[#173d2a]'
        }`}
      >
        <Icon name="store" size={22} />
      </span>
      <div>
        <div className={`text-lg font-extrabold leading-tight tracking-wide ${dark ? 'text-[#173d2a]' : 'text-white'}`}>
          SCMS
        </div>
        <div className={`text-xs ${dark ? 'text-[#435b4c]' : 'text-[#d5e5d8]'}`}>Retail Management</div>
      </div>
    </div>
  )
}
export default Brand
