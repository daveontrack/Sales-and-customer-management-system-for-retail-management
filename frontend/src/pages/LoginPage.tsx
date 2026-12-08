import { useState } from 'react'
import Brand from '../components/Brand'
import { control, primary, roles } from '../constants'
import { authService } from '../services/authService'
import type { Row } from '../types'

type LoginPageProps = {
  db?: Record<string, Row[]>
  onLogin: (userId: string) => void
}

export function LoginPage({ db, onLogin }: LoginPageProps) {
  const [error, setError] = useState('')
  const [loading, setLoading] = useState(false)
  return (
    <main className="grid min-h-screen place-items-center bg-[#173d2a] p-5">
      <section className="rounded-xl border border-[#e2e9e2] bg-white shadow-[0_2px_4px_#173d2a06] w-full max-w-md p-7">
        <Brand dark />
        <h1 className="mt-7 text-2xl font-bold">Sign in to SCMS</h1>
        <p className="mt-2 text-sm text-[#526359]">Addis Ababa retail workspace</p>
        <form
          className="mt-5 grid gap-3"
          onSubmit={async (e) => {
            e.preventDefault()
            const f = new FormData(e.currentTarget)
            const username = String(f.get('username') || '')
            const password = String(f.get('password') || '')
            setLoading(true)
            setError('')
            try {
              const res = await authService.login(username, password)
              localStorage.setItem('scms_access_token', res.accessToken)
              onLogin(res.user.userId)
            } catch (err: any) {
              setError(err?.data?.message || err?.message || 'Invalid username or password, or account is inactive.')
            } finally {
              setLoading(false)
            }
          }}
        >
          <label className="grid gap-1 text-sm">
            Username
            <input name="username" required className={control} />
          </label>
          <label className="grid gap-1 text-sm">
            Password
            <input name="password" type="password" required className={control} />
          </label>
          {error && <p role="alert" className="text-sm text-red-800">{error}</p>}
          <button className={primary} disabled={loading}>{loading ? 'Signing in…' : 'Sign in'}</button>
        </form>
        {/* {db && (
          <div className="mt-5 border-t border-[#e2e9e2] pt-4 text-sm">
            <b>Demo accounts</b>
            <p className="my-2 text-[#526359]">Initial password: <code>Demo123!</code></p>
            {roles.map((r, i) => (
              <div key={r} className="flex justify-between py-1">
                <span>{r}</span>
                <code>{db.Employees[i]?.Username}</code>
              </div>
            ))}
          </div>
        )} */}
      </section>
    </main>
  )
}
export default LoginPage