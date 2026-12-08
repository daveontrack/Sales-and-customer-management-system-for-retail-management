import React from 'react'
import type { AppApi } from '../types'
import { ReportsSection } from './ReportsSection'

export function ReportsPage({ app }: { app: AppApi }) {
  return <ReportsSection app={app} />
}
export default ReportsPage
