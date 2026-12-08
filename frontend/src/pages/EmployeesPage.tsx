import React from 'react'
import type { AppApi } from '../types'
import { CrudTable } from './CrudTable'

export function EmployeesPage({ app }: { app: AppApi }) {
  return <CrudTable app={app} />
}
export default EmployeesPage
