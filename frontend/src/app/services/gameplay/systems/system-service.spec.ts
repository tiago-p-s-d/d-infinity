import { environment } from '../../../../environments/environment';
import { describeServiceEndpoints } from '../../../testing/crud-service-test.helper';
import { SystemService } from './system-service';

const base = `${environment.apiUrl}/system`;

describeServiceEndpoints('SystemService', SystemService, [
  {
    name: 'get systems',
    call: (s) => s.getSystems(),
    expectedMethod: 'GET',
    expectedUrl: base,
    mockResponse: [],
  },
  {
    name: 'get system details',
    call: (s) => s.getSystemDetails(1),
    expectedMethod: 'GET',
    expectedUrl: `${base}/1/details`,
  },
  {
    name: 'create system',
    call: (s) => s.createSystem({ name: 'Homebrew' }),
    expectedMethod: 'POST',
    expectedUrl: base,
    expectedBody: { name: 'Homebrew' },
  },
  {
    name: 'clone system',
    call: (s) => s.cloneSystem(1, 'D&D Custom'),
    expectedMethod: 'POST',
    expectedUrl: `${base}/1/clone`,
    expectedBody: { name: 'D&D Custom' },
  },
  {
    name: 'delete system',
    call: (s) => s.deleteSystem(1),
    expectedMethod: 'DELETE',
    expectedUrl: `${base}/1`,
  },
]);
