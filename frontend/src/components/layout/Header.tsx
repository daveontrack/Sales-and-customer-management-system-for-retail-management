import Icon from '../Icon'
import type { Row } from '../../types'

type HeaderProps = {
  page: string
  mobile: boolean
  setMobile: (v: boolean) => void
  lowCount: number
  onAlerts: () => void
  onShow: () => void
}

export function Header({ page, mobile, setMobile, lowCount, onAlerts, onShow }: HeaderProps) {
  return (
    <header className="flex min-h-16 items-center justify-between gap-2 border-b border-[#e3ebe3] bg-white px-4 sm:px-7 print:hidden">
      <div className="flex items-center gap-3 text-sm">
        <button aria-label="Open navigation" onClick={() => setMobile(true)} className="grid size-11 place-items-center lg:hidden">
          <Icon name="menu" />
        </button>
        <span className="hidden text-[#526358] sm:inline">Workspace</span>
        <span className="hidden text-[#526358] sm:inline">/</span>
        <b>{page}</b>
      </div>
      <div className="flex items-center gap-3">
        <span className="hidden items-center gap-2 text-sm text-[#435b4c] sm:flex">
          <Icon name="store" size={16} /> Addis Ababa Branch
        </span>
        <button
          className="relative grid size-11 place-items-center rounded-lg border border-[#e4ebe4]"
          aria-label={`Notifications: ${lowCount} low stock products`}
          onClick={() => {
            onAlerts()
            onShow()
          }}
        >
          <Icon name="bell" />
          {lowCount > 0 && <i className="absolute right-2 top-2 size-2 rounded-full bg-[#d49935]" />}
        </button>
      </div>
    </header>
  )
}
export default Header
