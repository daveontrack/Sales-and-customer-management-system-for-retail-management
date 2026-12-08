import React from 'react'
import type { AppApi } from '../types'
import { CrudTable } from './CrudTable'

export function SuppliersPage({ app }: { app: AppApi }) {
  return <CrudTable app={app} />
}
export default SuppliersPage
