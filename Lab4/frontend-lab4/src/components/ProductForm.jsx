import { useState } from 'react';

export default function ProductForm({ initialData, onSubmit, onCancel }) {
  const [productName, setProductName] = useState(initialData?.productName || '');
  const [price, setPrice] = useState(initialData?.price || '');
  const [quantity, setQuantity] = useState(initialData?.quantity || '');

  const handleSubmit = (e) => {
    e.preventDefault();
    onSubmit({
      ...(initialData && { productId: initialData.productId }),
      productName,
      price: parseFloat(price),
      quantity: parseInt(quantity),
    });
  };

  return (
    <div className="modal-overlay">
      <div className="modal">
        <h3>{initialData ? 'Sửa sản phẩm' : 'Thêm sản phẩm'}</h3>
        <form onSubmit={handleSubmit}>
          <div className="form-group">
            <label>Tên sản phẩm</label>
            <input value={productName} onChange={(e) => setProductName(e.target.value)} required />
          </div>
          <div className="form-group">
            <label>Giá</label>
            <input type="number" step="0.01" min="0" value={price} onChange={(e) => setPrice(e.target.value)} required />
          </div>
          <div className="form-group">
            <label>Số lượng</label>
            <input type="number" min="0" value={quantity} onChange={(e) => setQuantity(e.target.value)} required />
          </div>
          <div className="modal-actions">
            <button type="submit">{initialData ? 'Cập nhật' : 'Thêm'}</button>
            <button type="button" className="btn-cancel" onClick={onCancel}>Hủy</button>
          </div>
        </form>
      </div>
    </div>
  );
}
