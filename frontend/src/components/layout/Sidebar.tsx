import Icon from '../Icon'
import Brand from '../Brand'
import { groups } from '../../constants'
import type { Row } from '../../types'

type SidebarProps = {
  mobile: boolean
  setMobile: (v: boolean) => void
  page: string
  role: string
  account: Row
  allowed: (p: string) => boolean
  navigate: (p: string) => void
  onLogout: () => void
}

export function Sidebar({ mobile, setMobile, page, role, account, allowed, navigate, onLogout }: SidebarProps) {
  return (
    <>
      {mobile && <button aria-label="Close navigation" onClick={() => setMobile(false)} className="fixed inset-0 z-20 bg-black/35 lg:hidden" />}
      <aside className={`fixed inset-y-0 left-0 z-30 flex w-61 flex-col bg-[#173d2a] text-white lg:translate-x-0 ${mobile ? 'translate-x-0' : '-translate-x-full'} print:hidden`}>
        <div className="border-b border-white/15 px-5 py-5"><Brand /></div>
        <nav aria-label="Main navigation" className="flex-1 overflow-y-auto px-3 py-3">
          {Object.entries(groups).map(([group, links]) => (
            <section key={group} className="mb-3">
              <h2 className="px-3 py-2 text-xs font-semibold tracking-widest text-[#c3d8c8]">{group}</h2>
              {links.filter(allowed).map((p) => (
                <button
                  key={p}
                  aria-current={page === p ? 'page' : undefined}
                  onClick={() => navigate(p)}
                  className={`flex min-h-11 w-full items-center gap-3 rounded-lg px-3 text-left text-sm ${page === p ? 'bg-[#356747] font-semibold text-white' : 'text-[#e3efe5] hover:bg-white/10'}`}
                >
                  <Icon name={p} />
                  {p}
                </button>
              ))}
            </section>
          ))}
        </nav>
        <div className="border-t border-white/15 p-3">
          <button
            onClick={onLogout}
            className="flex min-h-12 w-full items-center gap-3 rounded-lg px-2 text-left hover:bg-white/10"
            title="Sign out"
          >
            <span className="grid size-9 shrink-0 place-items-center rounded-full bg-[#dcebdc] text-sm font-bold text-[#173d2a]">
              {account.Name.split(' ').map((n) => n[0]).slice(0, 2).join('')}
            </span>
            <span className="min-w-0 flex-1">
              <b className="block truncate text-sm">{account.Name}</b>
              <span className="text-xs text-[#d5e5d8]">{role}</span>
            </span>
            <span aria-label="Sign out">↪</span>
          </button>
        </div>
      </aside>
    </>
  )
}
export default Sidebar
