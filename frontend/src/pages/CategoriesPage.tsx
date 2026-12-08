import React from 'react'
import type { AppApi } from '../types'
import { CrudTable } from './CrudTable'

export function CategoriesPage({ app }: { app: AppApi }) {
  return <CrudTable app={app} />
}
export default CategoriesPage
