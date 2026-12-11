// frontend/src/pages/CatalogPage.jsx
import { useEffect, useMemo, useState } from 'react'
import { useOutletContext } from 'react-router-dom'
import { Search, X } from 'lucide-react'
import WordReveal from '../components/WordReveal'
import ProductCard from '../components/ProductCard'
import { categories, sortOptions } from '../data/products'

export default function CatalogPage() {
  const { handleAddToCart } = useOutletContext() || {}

  const [products, setProducts] = useState([])
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState('')

  const [search, setSearch] = useState('')
  const [query, setQuery] = useState('')
  const [category, setCategory] = useState('Semua Produk')
  const [sortBy, setSortBy] = useState('popular')

  // State pagination
  const [currentPage, setCurrentPage] = useState(1)
  const [totalPages, setTotalPages] = useState(0)
  const [totalItems, setTotalItems] = useState(0)

  // Mengambil data produk dari ASP.NET Core API
  useEffect(() => {
    const fetchProducts = async () => {
      try {
        setLoading(true)
        setError('')

        const params = new URLSearchParams({
          page: currentPage,
          pageSize: 20,
          search: query,
          category: category,
          sortBy: sortBy,
        })

        const response = await fetch(
          `http://localhost:5263/api/products?${params.toString()}`
        )

        if (!response.ok) {
          throw new Error('Gagal mengambil data produk dari server.')
        }

        const data = await response.json()

        setProducts(data.items)
        setTotalItems(data.totalItems)
        setTotalPages(data.totalPages)
      } catch (err) {
        setError(err.message || 'Terjadi kesalahan saat mengambil produk.')
        setProducts([])
        setTotalItems(0)
        setTotalPages(0)
      } finally {
        setLoading(false)
      }
    }

    fetchProducts()
  }, [currentPage, query, category, sortBy])

  // Data sudah difilter dan diurutkan oleh backend.
  const filtered = useMemo(() => products, [products])

  // Mengubah halaman
  const handlePageChange = (page) => {
    if (page < 1 || page > totalPages || page === currentPage) {
      return
    }

    setCurrentPage(page)
  }

  return (
    <div className="mx-auto max-w-7xl px-5 pb-16 pt-6 md:px-8 md:pt-8">
      <div className="max-w-2xl">
        <p className="text-[11px] font-bold uppercase tracking-[0.16em] text-[#28633d]">
          Katalog
        </p>

        <WordReveal
          text="Semua Produk Kopyor Pati"
          className="mt-2 text-3xl font-bold tracking-tight text-[#113B24] sm:text-4xl"
        />

        <p className="mt-3 text-sm text-gray-500">
          Segar, beku, olahan, dan bahan baku B2B — langsung dari petani mitra.
        </p>
      </div>

      <form
        onSubmit={(e) => {
          e.preventDefault()
          setCurrentPage(1)
          setQuery(search)
        }}
        className="mt-8 flex flex-col gap-3 sm:flex-row sm:items-center"
      >
        <div className="relative flex-1">
          <Search className="pointer-events-none absolute left-3.5 top-1/2 h-4 w-4 -translate-y-1/2 text-gray-400" />

          <input
            value={search}
            onChange={(e) => setSearch(e.target.value)}
            placeholder="Cari produk, petani, lokasi..."
            className="w-full rounded-2xl border border-gray-200 bg-white py-3 pl-10 pr-10 text-sm outline-none ring-[#65a30d]/20 focus:border-[#65a30d] focus:ring-2"
          />

          {search && (
            <button
              type="button"
              onClick={() => {
                setSearch('')
                setQuery('')
                setCurrentPage(1)
              }}
              className="absolute right-3 top-1/2 -translate-y-1/2 text-gray-400 hover:text-gray-600"
            >
              <X className="h-4 w-4" />
            </button>
          )}
        </div>

        <select
          value={sortBy}
          onChange={(e) => {
            setSortBy(e.target.value)
            setCurrentPage(1)
          }}
          className="rounded-2xl border border-gray-200 bg-white px-4 py-3 text-sm font-medium outline-none focus:border-[#65a30d]"
        >
          {sortOptions.map((o) => (
            <option key={o.value} value={o.value}>
              {o.label}
            </option>
          ))}
        </select>
      </form>

      <div className="mt-5 flex flex-wrap gap-2">
        {categories.map((c) => (
          <button
            key={c}
            type="button"
            onClick={() => {
              setCategory(c)
              setCurrentPage(1)
            }}
            className={`rounded-full px-3.5 py-2 text-xs font-semibold transition ${
              category === c
                ? 'bg-[#65a30d] text-white shadow-sm'
                : 'bg-white text-gray-600 ring-1 ring-gray-200 hover:bg-gray-50'
            }`}
          >
            {c}
          </button>
        ))}
      </div>

      {loading ? (
        <p className="mt-10 text-center text-sm text-gray-500">
          Memuat produk...
        </p>
      ) : error ? (
        <p className="mt-10 text-center text-sm text-red-500">
          {error}
        </p>
      ) : (
        <>
          <p className="mt-6 text-xs text-gray-500">
            {totalItems} produk ditemukan
          </p>

          <div className="mt-4 grid gap-5 sm:grid-cols-2 lg:grid-cols-3">
            {filtered.map((p, i) => (
              <ProductCard
                key={p.id}
                product={p}
                index={i}
                onAddToCart={handleAddToCart}
              />
            ))}
          </div>

          {filtered.length === 0 && (
            <div className="mt-16 text-center text-sm text-gray-500">
              Tidak ada produk yang cocok.
            </div>
          )}

          {/* Navigasi pagination */}
          {totalPages > 1 && (
            <div className="mt-10 flex flex-wrap items-center justify-center gap-2">
              <button
                type="button"
                onClick={() => handlePageChange(currentPage - 1)}
                disabled={currentPage === 1}
                className="rounded-xl border border-gray-200 bg-white px-4 py-2 text-sm font-medium text-gray-600 transition hover:bg-gray-50 disabled:cursor-not-allowed disabled:opacity-40"
              >
                Sebelumnya
              </button>

              {Array.from(
                { length: totalPages },
                (_, index) => index + 1
              ).map((page) => (
                <button
                  key={page}
                  type="button"
                  onClick={() => handlePageChange(page)}
                  aria-current={currentPage === page ? 'page' : undefined}
                  className={`h-10 min-w-10 rounded-xl px-3 text-sm font-semibold transition ${
                    currentPage === page
                      ? 'bg-[#65a30d] text-white shadow-sm'
                      : 'border border-gray-200 bg-white text-gray-600 hover:bg-gray-50'
                  }`}
                >
                  {page}
                </button>
              ))}

              <button
                type="button"
                onClick={() => handlePageChange(currentPage + 1)}
                disabled={currentPage === totalPages}
                className="rounded-xl border border-gray-200 bg-white px-4 py-2 text-sm font-medium text-gray-600 transition hover:bg-gray-50 disabled:cursor-not-allowed disabled:opacity-40"
              >
                Selanjutnya
              </button>
            </div>
          )}

          {totalItems > 0 && (
            <p className="mt-3 text-center text-xs text-gray-400">
              Halaman {currentPage} dari {totalPages}
            </p>
          )}
        </>
      )}
    </div>
  )
}
