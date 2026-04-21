import { useState, useEffect } from 'react';
import { useNavigate } from 'react-router-dom';
import api from '../api/api';
import ProductForm from '../components/ProductForm';

export default function Products() {
  const [products, setProducts] = useState([]);
  const [showForm, setShowForm] = useState(false);
  const [editProduct, setEditProduct] = useState(null);
  const [error, setError] = useState('');
  const navigate = useNavigate();

  const fetchProducts = async () => {
    try {
      const res = await api.get('/product');
      setProducts(res.data);
    } catch {
      setError('Không thể tải danh sách sản phẩm');
    }
  };

  useEffect(() => {
    fetchProducts();
  }, []);

  const handleAdd = async (product) => {
    try {
      await api.post('/product', product);
      setShowForm(false);
      fetchProducts();
    } catch {
      setError('Thêm sản phẩm thất bại');
    }
  };

  const handleEdit = async (product) => {
    try {
      await api.put(`/product/${product.productId}`, product);
      setEditProduct(null);
      fetchProducts();
    } catch {
      setError('Cập nhật sản phẩm thất bại');
    }
  };

  const handleDelete = async (id) => {
    if (!window.confirm('Bạn có chắc muốn xóa sản phẩm này?')) return;
    try {
      await api.delete(`/product/${id}`);
      fetchProducts();
    } catch {
      setError('Xóa sản phẩm thất bại');
    }
  };

  const handleLogout = () => {
    localStorage.removeItem('token');
    navigate('/login');
  };

  return (
    <div className="products-container">
      <div className="products-header">
        <h2>Quản lý sản phẩm</h2>
        <div>
          <button onClick={() => setShowForm(true)}>Thêm sản phẩm</button>
          <button className="btn-logout" onClick={handleLogout}>Đăng xuất</button>
        </div>
      </div>

      {error && <p className="error">{error}</p>}

      <table>
        <thead>
          <tr>
            <th>ID</th>
            <th>Tên sản phẩm</th>
            <th>Giá</th>
            <th>Số lượng</th>
            <th>Thao tác</th>
          </tr>
        </thead>
        <tbody>
          {products.map((p) => (
            <tr key={p.productId}>
              <td>{p.productId}</td>
              <td>{p.productName}</td>
              <td>{p.price.toLocaleString()}</td>
              <td>{p.quantity}</td>
              <td>
                <button className="btn-edit" onClick={() => setEditProduct(p)}>Sửa</button>
                <button className="btn-delete" onClick={() => handleDelete(p.productId)}>Xóa</button>
              </td>
            </tr>
          ))}
          {products.length === 0 && (
            <tr><td colSpan="5" style={{ textAlign: 'center' }}>Chưa có sản phẩm nào</td></tr>
          )}
        </tbody>
      </table>

      {showForm && <ProductForm onSubmit={handleAdd} onCancel={() => setShowForm(false)} />}
      {editProduct && <ProductForm initialData={editProduct} onSubmit={handleEdit} onCancel={() => setEditProduct(null)} />}
    </div>
  );
}
