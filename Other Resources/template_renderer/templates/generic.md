<table>
  <thead>
    <tr>
      {%- for cell in columns %}
      <th>{{ cell }}</th>
      {%- endfor %}
    </tr>
  </thead>
  <tbody>
    {%- for row in rows %}
    <tr>
      {%- for cell in columns %}
      <td>{{ row[cell] }}</td>
      {%- endfor %}
    </tr>
    {%- endfor %}
  </tbody>
</table>
