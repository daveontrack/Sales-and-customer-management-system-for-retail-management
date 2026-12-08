const paths: Record<string, string> = {
  Dashboard: 'M3 3h7v7H3z M14 3h7v7h-7z M3 14h7v7H3z M14 14h7v7h-7z',
  'POS / Sales': 'M2 3h3l3 12h11l3-9H6 M9 21h.01 M19 21h.01',
  Products: 'M3 7l9-4 9 4v10l-9 4-9-4z M3 7l9 4 9-4 M12 11v10',
  Categories: 'M3 7h7l2 2h9v11H3z',
  Inventory: 'M4 4h16v5H4z M5 9v11h14V9 M10 13h4',
  Purchases: 'M6 3h12v18l-3-2-3 2-3-2-3 2z M9 8h6 M9 12h6',
  Customers: 'M16 21v-3a4 4 0 0 0-4-4H6a4 4 0 0 0-4 4v3 M22 21v-3a4 4 0 0 0-3-4 M13 7a4 4 0 1 1-8 0 4 4 0 0 1 8 0 M17 3a4 4 0 0 1 0 8',
  Suppliers: 'M2 5h13v12H2z M15 9h4l3 4v4h-7 M6 20h.01 M18 20h.01',
  Reports: 'M4 3v17h17 M8 15v-4 M13 15V7 M18 15V4',
  Employees: 'M4 5h16v14H4z M8 10h3 M8 14h8',
  'Audit Logs': 'M12 8v5l3 2 M3 12a9 9 0 1 0 9-9 M3 4v5h5',
  Settings: 'M12 3v3 M12 18v3 M3 12h3 M18 12h3 M6 6l2 2 M16 16l2 2 M6 18l2-2 M16 8l2-2 M17 12a5 5 0 1 1-10 0 5 5 0 0 1 10 0',
  bell: 'M5 17h14l-2-3V9A5 5 0 0 0 7 9v5z M10 21h4',
  calendar: 'M4 6h16v15H4z M8 3v6 M16 3v6 M4 11h16',
  trend: 'm3 17 6-6 4 4 8-9 M15 6h6v6',
  wallet: 'M4 5h15v14H4z M15 10h6v5h-6z',
  alert: 'M12 3 2 21h20z M12 9v5 M12 17h.01',
  menu: 'M4 6h16 M4 12h16 M4 18h16',
  store: 'M3 9 5 4h14l2 5 M3 9v3a3 3 0 0 0 5 2 3 3 0 0 0 4 0 3 3 0 0 0 4 0 3 3 0 0 0 5-2V9z M5 15v6h14v-6 M10 21v-5h4v5',
}

export function Icon({ name, size = 19 }: { name: string; size?: number }) {
  return (
    <svg
      width={size}
      height={size}
      viewBox="0 0 24 24"
      fill="none"
      stroke="currentColor"
      strokeWidth="1.65"
      strokeLinecap="round"
      strokeLinejoin="round"
      aria-hidden="true"
    >
      <path d={paths[name] || paths.Products} />
    </svg>
  )
}
export default Icon
