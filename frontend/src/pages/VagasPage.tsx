import { Header } from '../components/Common/Header';
import { Sidebar } from '../components/Common/Sidebar';
import { VagasList } from '../components/Vagas/VagasList';
import '../styles/common.css';

export default function VagasPage() {
  return (
    <div className="page-container">
      <Sidebar />
      <div className="page-wrapper">
        <Header />
        <main className="page-content">
          <VagasList />
        </main>
      </div>
    </div>
  );
}
