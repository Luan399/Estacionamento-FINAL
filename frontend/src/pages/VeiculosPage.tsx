import { Header } from '../components/Common/Header';
import { Sidebar } from '../components/Common/Sidebar';
import { VeiculosList } from '../components/Veiculos/VeiculosList';
import '../styles/common.css';

export default function VeiculosPage() {
  return (
    <div className="page-container">
      <Sidebar />
      <div className="page-wrapper">
        <Header />
        <main className="page-content">
          <VeiculosList />
        </main>
      </div>
    </div>
  );
}
