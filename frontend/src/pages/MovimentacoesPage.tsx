import { Header } from '../components/Common/Header';
import { Sidebar } from '../components/Common/Sidebar';
import { MovimentacaosList } from '../components/Movimentacoes/MovimentacaosList';
import '../styles/common.css';

export default function MovimentacoesPage() {
  return (
    <div className="page-container">
      <Sidebar />
      <div className="page-wrapper">
        <Header />
        <main className="page-content">
          <MovimentacaosList />
        </main>
      </div>
    </div>
  );
}
